using System.Runtime.CompilerServices;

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
    private readonly Dictionary<string, DataType> typeAliases = new(StringComparer.Ordinal);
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
    ///  top_level_item = array_alias | function_declaration | statement ;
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
            else if (current.Type == TokenType.Type)
            {
                ParseArrayAlias();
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
    ///  array_alias = "type" , identifier , "=" , scalar_type , "[" , "]" , ";" ;
    /// </summary>
    private void ParseArrayAlias()
    {
        Advance();
        Token nameToken = current;
        string name = ExpectIdentifier("имя типа");
        Expect(TokenType.Assign, "=");
        DataType elementType = ParseScalarType();
        Expect(TokenType.OpenBracket, "[");
        Expect(TokenType.CloseBracket, "]");
        Expect(TokenType.Semicolon, ";");

        if (!typeAliases.TryAdd(name, ArrayTypes.Of(elementType)!.Value))
        {
            throw new SyntaxException($"тип '{name}' уже объявлен", nameToken.Line, nameToken.Column);
        }
    }

    /// <summary>
    ///  type = scalar_type , [ "[" , "]" ] | identifier ;
    /// </summary>
    private DataType ParseType()
    {
        if (current.Type == TokenType.Identifier && typeAliases.TryGetValue(current.Value!.ToString(), out DataType alias))
        {
            Advance();
            return alias;
        }

        DataType type = ParseScalarType();
        if (current.Type != TokenType.OpenBracket)
        {
            return type;
        }

        Advance();
        Expect(TokenType.CloseBracket, "]");
        return ArrayTypes.Of(type)!.Value;
    }

    /// <summary>
    ///  scalar_type = "int" | "float" | "bool" | "str" ;
    /// </summary>
    private DataType ParseScalarType()
    {
        DataType type = current.Type switch
        {
            TokenType.Int => DataType.Int,
            TokenType.Float => DataType.Float,
            TokenType.Bool => DataType.Bool,
            TokenType.Str => DataType.Str,
            _ => throw UnexpectedToken("имя типа"),
        };
        Advance();

        return type;
    }

    /// <summary>
    ///  statement = variable_declaration | return_statement | if_statement | while_statement | for_statement
    ///            | break_statement | continue_statement | block | expression_statement ;
    /// </summary>
    private Statement ParseStatement()
    {
        return current.Type switch
        {
            TokenType.Let => ParseVariableDeclaration(),
            TokenType.Return => ParseReturnStatement(),
            TokenType.If => ParseIfStatement(),
            TokenType.While => ParseWhileStatement(),
            TokenType.For => ParseForStatement(),
            TokenType.Break => ParseBreakStatement(),
            TokenType.Continue => ParseContinueStatement(),
            TokenType.OpenBrace => ParseBlock(),
            _ => ParseExpressionStatement(),
        };
    }

    /// <summary>
    ///  variable_declaration = variable_definition , ";" ;
    /// </summary>
    private DeclarationStatement ParseVariableDeclaration()
    {
        DeclarationStatement declaration = ParseVariableDefinition();
        Expect(TokenType.Semicolon, ";");

        return declaration;
    }

    /// <summary>
    ///  variable_definition = "let" , identifier , ":" , type , "=" , expression ;
    /// </summary>
    private DeclarationStatement ParseVariableDefinition()
    {
        Expect(TokenType.Let, "let");
        string name = ExpectIdentifier("имя переменной");
        Expect(TokenType.Colon, ":");
        DataType type = ParseType();
        Expect(TokenType.Assign, "=");
        Expression initialValue = ParseExpression();

        return new DeclarationStatement(new VariableDeclaration(name, type, initialValue));
    }

    /// <summary>
    ///  if_statement = "if" , "(" , expression , ")" , block , [ "else" , ( if_statement | block ) ] ;
    /// </summary>
    private IfStatement ParseIfStatement()
    {
        CheckNesting();
        Expect(TokenType.If, "if");
        Expression condition = ParseCondition();
        BlockStatement thenBranch = ParseBlock();

        Statement? elseBranch = null;
        if (current.Type == TokenType.Else)
        {
            Advance();
            elseBranch = current.Type == TokenType.If ? ParseIfStatement() : ParseBlock();
        }

        return new IfStatement(condition, thenBranch, elseBranch);
    }

    /// <summary>
    ///  while_statement = "while" , "(" , expression , ")" , block ;
    /// </summary>
    private WhileStatement ParseWhileStatement()
    {
        Expect(TokenType.While, "while");
        Expression condition = ParseCondition();
        BlockStatement body = ParseBlock();

        return new WhileStatement(condition, body);
    }

    /// <summary>
    ///  for_statement = "for" , "(" , [ for_initializer ] , ";" , expression , ";" , [ expression ] , ")" , block ;
    ///  for_initializer = variable_definition | expression ;
    /// </summary>
    private ForStatement ParseForStatement()
    {
        Expect(TokenType.For, "for");
        Expect(TokenType.OpenParenthesis, "(");

        Statement? initializer = current.Type switch
        {
            TokenType.Semicolon => null,
            TokenType.Let => ParseVariableDefinition(),
            _ => new ExpressionStatement(ParseExpression()),
        };
        Expect(TokenType.Semicolon, ";");

        Expression condition = ParseExpression();
        Expect(TokenType.Semicolon, ";");

        Expression? step = current.Type == TokenType.CloseParenthesis ? null : ParseExpression();
        Expect(TokenType.CloseParenthesis, ")");

        BlockStatement body = ParseBlock();

        return new ForStatement(initializer, condition, step, body);
    }

    /// <summary>
    ///  break_statement = "break" , ";" ;
    /// </summary>
    private BreakStatement ParseBreakStatement()
    {
        Expect(TokenType.Break, "break");
        Expect(TokenType.Semicolon, ";");

        return new BreakStatement();
    }

    /// <summary>
    ///  continue_statement = "continue" , ";" ;
    /// </summary>
    private ContinueStatement ParseContinueStatement()
    {
        Expect(TokenType.Continue, "continue");
        Expect(TokenType.Semicolon, ";");

        return new ContinueStatement();
    }

    /// <summary>
    ///  Условие ветвления или цикла: "(" , expression , ")" .
    /// </summary>
    private Expression ParseCondition()
    {
        Expect(TokenType.OpenParenthesis, "(");
        Expression condition = ParseExpression();
        Expect(TokenType.CloseParenthesis, ")");

        return condition;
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
        CheckNesting();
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
    ///  assignment_expression = logical_or_expression , [ "=" , assignment_expression ] ;
    ///  Левым операндом присваивания может быть только переменная или элемент массива.
    /// </summary>
    private Expression ParseAssignmentExpression()
    {
        CheckNesting();
        Expression left = ParseLogicalOrExpression();
        if (current.Type != TokenType.Assign)
        {
            return left;
        }

        if (left is not (VariableAccessExpression or IndexExpression))
        {
            throw new SyntaxException("слева от '=' ожидалась переменная или элемент массива", current.Line, current.Column);
        }

        Advance();
        Expression value = ParseAssignmentExpression();

        return left is IndexExpression element
            ? new ElementAssignmentExpression(element, value)
            : new AssignmentExpression(((VariableAccessExpression)left).Name, value);
    }

    /// <summary>
    ///  logical_or_expression = logical_and_expression , { "||" , logical_and_expression } ;
    /// </summary>
    private Expression ParseLogicalOrExpression()
    {
        return ParseLeftAssociative(
            ParseLogicalAndExpression,
            type => type == TokenType.Or ? BinaryOperation.LogicalOr : null
        );
    }

    /// <summary>
    ///  logical_and_expression = equality_expression , { "&amp;&amp;" , equality_expression } ;
    /// </summary>
    private Expression ParseLogicalAndExpression()
    {
        return ParseLeftAssociative(
            ParseEqualityExpression,
            type => type == TokenType.And ? BinaryOperation.LogicalAnd : null
        );
    }

    /// <summary>
    ///  equality_expression = relational_expression , { ( "==" | "!=" ) , relational_expression } ;
    /// </summary>
    private Expression ParseEqualityExpression()
    {
        return ParseLeftAssociative(
            ParseRelationalExpression,
            type => type switch
            {
                TokenType.Equal => BinaryOperation.Equal,
                TokenType.NotEqual => BinaryOperation.NotEqual,
                _ => null,
            }
        );
    }

    /// <summary>
    ///  relational_expression = additive_expression , { ( "&lt;" | "&lt;=" | "&gt;" | "&gt;=" ) , additive_expression } ;
    /// </summary>
    private Expression ParseRelationalExpression()
    {
        return ParseLeftAssociative(
            ParseAdditiveExpression,
            type => type switch
            {
                TokenType.Less => BinaryOperation.Less,
                TokenType.LessOrEqual => BinaryOperation.LessOrEqual,
                TokenType.Greater => BinaryOperation.Greater,
                TokenType.GreaterOrEqual => BinaryOperation.GreaterOrEqual,
                _ => null,
            }
        );
    }

    /// <summary>
    ///  additive_expression = multiplicative_expression , { ( "+" | "-" ) , multiplicative_expression } ;
    /// </summary>
    private Expression ParseAdditiveExpression()
    {
        return ParseLeftAssociative(
            ParseMultiplicativeExpression,
            type => type switch
            {
                TokenType.Plus => BinaryOperation.Add,
                TokenType.Minus => BinaryOperation.Subtract,
                _ => null,
            }
        );
    }

    /// <summary>
    ///  multiplicative_expression = unary_expression , { ( "*" | "/" | "%" ) , unary_expression } ;
    /// </summary>
    private Expression ParseMultiplicativeExpression()
    {
        return ParseLeftAssociative(
            ParseUnaryExpression,
            type => type switch
            {
                TokenType.Multiply => BinaryOperation.Multiply,
                TokenType.Divide => BinaryOperation.Divide,
                TokenType.Modulo => BinaryOperation.Modulo,
                _ => null,
            }
        );
    }

    /// <summary>
    ///  Разбирает последовательность операндов, разделённых левоассоциативными бинарными операциями одного приоритета:
    ///  operand , { operator , operand } ;
    /// </summary>
    /// <param name="parseOperand">Разбирает операнд — выражение с более высоким приоритетом.</param>
    /// <param name="getOperation">Возвращает операцию для лексемы либо <c>null</c>, если лексема не является оператором.</param>
    private Expression ParseLeftAssociative(Func<Expression> parseOperand, Func<TokenType, BinaryOperation?> getOperation)
    {
        Expression result = parseOperand();
        while (getOperation(current.Type) is BinaryOperation operation)
        {
            Advance();
            Expression right = parseOperand();

            result = new BinaryOperationExpression(result, operation, right);
        }

        return result;
    }

    /// <summary>
    ///  unary_expression = ( "-" | "!" ) , unary_expression | postfix_expression ;
    /// </summary>
    private Expression ParseUnaryExpression()
    {
        CheckNesting();
        UnaryOperation? operation = current.Type switch
        {
            TokenType.Minus => UnaryOperation.Minus,
            TokenType.Not => UnaryOperation.LogicalNot,
            _ => null,
        };

        if (operation is UnaryOperation unaryOperation)
        {
            Advance();
            return new UnaryOperationExpression(unaryOperation, ParseUnaryExpression());
        }

        return ParsePostfixExpression();
    }

    /// <summary>
    ///  postfix_expression = primary_expression , { "[" , expression , "]" } ;
    /// </summary>
    private Expression ParsePostfixExpression()
    {
        Expression target = ParsePrimaryExpression();
        while (current.Type == TokenType.OpenBracket)
        {
            Advance();
            Expression index = ParseExpression();
            Expect(TokenType.CloseBracket, "]");
            target = new IndexExpression(target, index);
        }

        return target;
    }

    /// <summary>
    ///  array_literal = "[" , expression_list , "]" | scalar_type , "[" , "]" ;
    ///  primary_expression = integer_literal | float_literal | string_literal | "true" | "false"
    ///                     | array_literal | identifier , [ call_arguments ] | "(" , expression , ")" ;
    /// </summary>
    private Expression ParsePrimaryExpression()
    {
        switch (current.Type)
        {
            case TokenType.IntegerLiteral:
                int value = current.Value!.ToInt();
                Advance();
                return new LiteralExpression(value);

            case TokenType.FloatLiteral:
                double floatValue = current.Value!.ToDouble();
                Advance();
                return new LiteralExpression(floatValue);

            case TokenType.True or TokenType.False:
                bool isTrue = current.Type == TokenType.True;
                Advance();
                return new LiteralExpression(isTrue);

            case TokenType.StringLiteral:
                string text = current.Value!.ToString();
                Advance();
                return new LiteralExpression(text);

            case TokenType.OpenBracket:
                Advance();
                List<Expression> elements = ParseExpressionList();
                Expect(TokenType.CloseBracket, "]");
                return new ArrayExpression(elements);

            case TokenType.Int or TokenType.Float or TokenType.Bool or TokenType.Str:
                DataType elementType = ParseScalarType();
                Expect(TokenType.OpenBracket, "[");
                Expect(TokenType.CloseBracket, "]");
                return new ArrayExpression([], elementType);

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
    ///  call_arguments = "(" , [ expression_list ] , ")" ;
    /// </summary>
    private List<Expression> ParseCallArguments()
    {
        Expect(TokenType.OpenParenthesis, "(");
        List<Expression> arguments = current.Type == TokenType.CloseParenthesis ? [] : ParseExpressionList();
        Expect(TokenType.CloseParenthesis, ")");

        return arguments;
    }

    /// <summary>
    ///  expression_list = expression , { "," , expression } ;
    /// </summary>
    private List<Expression> ParseExpressionList()
    {
        List<Expression> expressions = [ParseExpression()];
        while (current.Type == TokenType.Comma)
        {
            Advance();
            expressions.Add(ParseExpression());
        }

        return expressions;
    }

    /// <summary>
    ///  Проверяет, что стека хватает для разбора вложенной конструкции.
    ///  Вызывается в каждом методе, через который проходит рекурсия правил грамматики.
    /// </summary>
    /// <exception cref="SyntaxException">Если вложенность слишком глубокая.</exception>
    private void CheckNesting()
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new SyntaxException("слишком глубокая вложенность", current.Line, current.Column);
        }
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