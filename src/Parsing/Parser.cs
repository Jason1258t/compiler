using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using Lexing;

namespace Parsing;

/// <summary>
///  Синтаксический анализатор языка DotScript, работающий методом рекурсивного спуска.
///  Строит абстрактное синтаксическое дерево (AST) программы: каждый метод разбора
///  правила грамматики возвращает узел AST.
/// </summary>
public class Parser
{
    private readonly Lexer lexer;
    private Token current;

    /// <summary>
    ///  Истина, пока разбирается тело функции: только там допускается инструкция <c>return</c>.
    /// </summary>
    private bool isInsideFunction;

    public Parser(string sourceCode)
    {
        lexer = new Lexer(sourceCode);
        current = new Token(TokenType.EndOfFile);
    }

    /// <summary>
    ///  Разбирает программу.
    ///  program = { top_level_item } ;
    ///  top_level_item = function_declaration | statement ;
    /// </summary>
    /// <exception cref="LexicalException">При лексической ошибке.</exception>
    /// <exception cref="SyntaxException">При синтаксической ошибке.</exception>
    public ProgramNode ParseProgram()
    {
        Advance();

        List<FunctionDeclaration> functions = [];
        List<Statement> statements = [];
        while (current.Type != TokenType.EndOfFile)
        {
            if (current.Type == TokenType.Fn)
            {
                functions.Add(ParseFunctionDeclaration());
            }
            else
            {
                statements.Add(ParseStatement());
            }
        }

        return new ProgramNode(functions, statements);
    }

    /// <summary>
    ///  function_declaration = "fn" , identifier , "(" , [ parameter_list ] , ")" , [ ":" , type ] , block ;
    /// </summary>
    private FunctionDeclaration ParseFunctionDeclaration()
    {
        Expect(TokenType.Fn, "fn");
        string name = ExpectIdentifier("имя функции");

        Expect(TokenType.OpenParenthesis, "(");
        List<ParameterDeclaration> parameters = current.Type == TokenType.CloseParenthesis ? [] : ParseParameterList();
        Expect(TokenType.CloseParenthesis, ")");

        DataType? resultType = null;
        if (current.Type == TokenType.Colon)
        {
            Advance();
            resultType = ParseType();
        }

        isInsideFunction = true;
        BlockStatement body = ParseBlock();
        isInsideFunction = false;

        return new FunctionDeclaration(name, parameters, resultType, body);
    }

    /// <summary>
    ///  parameter_list = parameter , { "," , parameter } ;
    /// </summary>
    private List<ParameterDeclaration> ParseParameterList()
    {
        List<ParameterDeclaration> parameters = [ParseParameter()];
        while (current.Type == TokenType.Comma)
        {
            Advance();
            parameters.Add(ParseParameter());
        }

        return parameters;
    }

    /// <summary>
    ///  parameter = identifier , ":" , type ;
    /// </summary>
    private ParameterDeclaration ParseParameter()
    {
        string name = ExpectIdentifier("имя параметра");
        Expect(TokenType.Colon, ":");
        DataType type = ParseType();

        return new ParameterDeclaration(name, type);
    }

    /// <summary>
    ///  type = "int" ;
    /// </summary>
    private DataType ParseType()
    {
        Expect(TokenType.Int, "int");
        return DataType.Int;
    }

    /// <summary>
    ///  statement = variable_declaration | return_statement | block | expression_statement ;
    /// </summary>
    private Statement ParseStatement()
    {
        return current.Type switch
        {
            TokenType.Let => ParseVariableDeclaration(),
            TokenType.Return => ParseReturnStatement(),
            TokenType.OpenBrace => ParseBlock(),
            _ => ParseExpressionStatement(),
        };
    }

    /// <summary>
    ///  variable_declaration = "let" , identifier , ":" , type , "=" , expression , ";" ;
    /// </summary>
    private DeclarationStatement ParseVariableDeclaration()
    {
        Expect(TokenType.Let, "let");
        string name = ExpectIdentifier("имя переменной");
        Expect(TokenType.Colon, ":");
        DataType type = ParseType();
        Expect(TokenType.Assign, "=");
        Expression initialValue = ParseExpression();
        Expect(TokenType.Semicolon, ";");

        return new DeclarationStatement(new VariableDeclaration(name, type, initialValue));
    }

    /// <summary>
    ///  return_statement = "return" , [ expression ] , ";" ;
    ///  Инструкция допускается только в теле функции.
    /// </summary>
    private ReturnStatement ParseReturnStatement()
    {
        if (!isInsideFunction)
        {
            throw new SyntaxException("инструкция return допускается только в теле функции", current.Line, current.Column);
        }

        Expect(TokenType.Return, "return");
        Expression? value = current.Type == TokenType.Semicolon ? null : ParseExpression();
        Expect(TokenType.Semicolon, ";");

        return new ReturnStatement(value);
    }

    /// <summary>
    ///  block = "{" , { statement } , "}" ;
    /// </summary>
    private BlockStatement ParseBlock()
    {
        Expect(TokenType.OpenBrace, "{");
        List<Statement> statements = [];
        while (current.Type is not (TokenType.CloseBrace or TokenType.EndOfFile))
        {
            statements.Add(ParseStatement());
        }

        Expect(TokenType.CloseBrace, "}");

        return new BlockStatement(statements);
    }

    /// <summary>
    ///  expression_statement = expression , ";" ;
    /// </summary>
    private ExpressionStatement ParseExpressionStatement()
    {
        Expression expression = ParseExpression();
        Expect(TokenType.Semicolon, ";");

        return new ExpressionStatement(expression);
    }

    /// <summary>
    ///  expression = assignment_expression ;
    /// </summary>
    private Expression ParseExpression()
    {
        return ParseAssignmentExpression();
    }

    /// <summary>
    ///  assignment_expression = additive_expression , [ "=" , assignment_expression ] ;
    ///  Левым операндом присваивания может быть только имя переменной.
    /// </summary>
    private Expression ParseAssignmentExpression()
    {
        Expression left = ParseAdditiveExpression();
        if (current.Type != TokenType.Assign)
        {
            return left;
        }

        if (left is not VariableAccessExpression variable)
        {
            throw new SyntaxException("слева от '=' ожидалось имя переменной", current.Line, current.Column);
        }

        Advance();
        Expression value = ParseAssignmentExpression();

        return new AssignmentExpression(variable.Name, value);
    }

    /// <summary>
    ///  additive_expression = multiplicative_expression , { ( "+" | "-" ) , multiplicative_expression } ;
    /// </summary>
    private Expression ParseAdditiveExpression()
    {
        Expression result = ParseMultiplicativeExpression();
        while (current.Type is TokenType.Plus or TokenType.Minus)
        {
            BinaryOperation operation = current.Type == TokenType.Plus ? BinaryOperation.Add : BinaryOperation.Subtract;
            Advance();
            Expression right = ParseMultiplicativeExpression();

            result = new BinaryOperationExpression(result, operation, right);
        }

        return result;
    }

    /// <summary>
    ///  multiplicative_expression = unary_expression , { ( "*" | "/" | "%" ) , unary_expression } ;
    /// </summary>
    private Expression ParseMultiplicativeExpression()
    {
        Expression result = ParseUnaryExpression();
        while (current.Type is TokenType.Multiply or TokenType.Divide or TokenType.Modulo)
        {
            BinaryOperation operation = current.Type switch
            {
                TokenType.Multiply => BinaryOperation.Multiply,
                TokenType.Divide => BinaryOperation.Divide,
                _ => BinaryOperation.Modulo,
            };
            Advance();
            Expression right = ParseUnaryExpression();

            result = new BinaryOperationExpression(result, operation, right);
        }

        return result;
    }

    /// <summary>
    ///  unary_expression = "-" , unary_expression | primary_expression ;
    /// </summary>
    private Expression ParseUnaryExpression()
    {
        if (current.Type == TokenType.Minus)
        {
            Advance();
            return new UnaryMinusExpression(ParseUnaryExpression());
        }

        return ParsePrimaryExpression();
    }

    /// <summary>
    ///  primary_expression = integer_literal | identifier , [ call_arguments ] | "(" , expression , ")" ;
    /// </summary>
    private Expression ParsePrimaryExpression()
    {
        switch (current.Type)
        {
            case TokenType.IntegerLiteral:
                int value = current.Value!.ToInt();
                Advance();
                return new LiteralExpression(value);

            case TokenType.Identifier:
                string name = current.Value!.ToString();
                Advance();
                return current.Type == TokenType.OpenParenthesis
                    ? new FunctionCallExpression(name, ParseCallArguments())
                    : new VariableAccessExpression(name);

            case TokenType.OpenParenthesis:
                Advance();
                Expression result = ParseExpression();
                Expect(TokenType.CloseParenthesis, ")");
                return result;

            default:
                throw UnexpectedToken("выражение");
        }
    }

    /// <summary>
    ///  call_arguments = "(" , [ argument_list ] , ")" ;
    /// </summary>
    private List<Expression> ParseCallArguments()
    {
        Expect(TokenType.OpenParenthesis, "(");
        List<Expression> arguments = current.Type == TokenType.CloseParenthesis ? [] : ParseArgumentList();
        Expect(TokenType.CloseParenthesis, ")");

        return arguments;
    }

    /// <summary>
    ///  argument_list = expression , { "," , expression } ;
    /// </summary>
    private List<Expression> ParseArgumentList()
    {
        List<Expression> arguments = [ParseExpression()];
        while (current.Type == TokenType.Comma)
        {
            Advance();
            arguments.Add(ParseExpression());
        }

        return arguments;
    }

    /// <summary>
    ///  Переходит к следующей лексеме.
    /// </summary>
    private void Advance()
    {
        current = lexer.ParseToken();
    }

    /// <summary>
    ///  Проверяет, что текущая лексема имеет ожидаемый тип, и переходит к следующей.
    /// </summary>
    private void Expect(TokenType type, string text)
    {
        if (current.Type != type)
        {
            throw UnexpectedToken($"'{text}'");
        }

        Advance();
    }

    /// <summary>
    ///  Проверяет, что текущая лексема — идентификатор, переходит к следующей лексеме и возвращает имя.
    /// </summary>
    /// <param name="expected">Описание ожидаемого имени для сообщения об ошибке.</param>
    private string ExpectIdentifier(string expected)
    {
        if (current.Type != TokenType.Identifier)
        {
            throw UnexpectedToken(expected);
        }

        string name = current.Value!.ToString();
        Advance();

        return name;
    }

    /// <summary>
    ///  Создаёт ошибку о том, что вместо текущей лексемы ожидалось <paramref name="expected"/>.
    /// </summary>
    private SyntaxException UnexpectedToken(string expected)
    {
        string actual = current.Type == TokenType.EndOfFile
            ? "получен конец файла"
            : $"получено '{current.Text}'";

        return new SyntaxException($"ожидалось {expected}, {actual}", current.Line, current.Column);
    }
}