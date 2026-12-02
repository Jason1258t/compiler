using System.Text;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Parsing.UnitTests.Helpers;

/// <summary>
///  Печатает AST в однострочный текст, по которому видна структура дерева:
///  каждая операция заключается в скобки, инструкции разделяются пробелом.
/// </summary>
public sealed class AstPrinter : IAstVisitor
{
    private readonly StringBuilder text = new();

    public static string Print(AstNode node)
    {
        AstPrinter printer = new();
        node.Accept(printer);
        return printer.text.ToString();
    }

    public void Visit(ProgramNode program)
    {
        PrintSeparated([.. program.Functions, .. program.Statements], " ");
    }

    public void Visit(LiteralExpression expression)
    {
        text.Append(expression.Value);
    }

    public void Visit(VariableAccessExpression expression)
    {
        text.Append(expression.Name);
    }

    public void Visit(AssignmentExpression expression)
    {
        text.Append('(').Append(expression.VariableName).Append(" = ");
        expression.Value.Accept(this);
        text.Append(')');
    }

    public void Visit(UnaryMinusExpression expression)
    {
        text.Append("(-");
        expression.Operand.Accept(this);
        text.Append(')');
    }

    public void Visit(BinaryOperationExpression expression)
    {
        string operation = expression.Operation switch
        {
            BinaryOperation.Add => "+",
            BinaryOperation.Subtract => "-",
            BinaryOperation.Multiply => "*",
            BinaryOperation.Divide => "/",
            BinaryOperation.Modulo => "%",
            _ => throw new ArgumentException($"Неизвестная операция {expression.Operation}", nameof(expression)),
        };

        text.Append('(');
        expression.Left.Accept(this);
        text.Append(' ').Append(operation).Append(' ');
        expression.Right.Accept(this);
        text.Append(')');
    }

    public void Visit(FunctionCallExpression expression)
    {
        text.Append(expression.Name).Append('(');
        PrintSeparated(expression.Arguments, ", ");
        text.Append(')');
    }

    public void Visit(ExpressionStatement statement)
    {
        statement.Expression.Accept(this);
        text.Append(';');
    }

    public void Visit(DeclarationStatement statement)
    {
        statement.Declaration.Accept(this);
    }

    public void Visit(BlockStatement statement)
    {
        text.Append("{ ");
        foreach (Statement nested in statement.Statements)
        {
            nested.Accept(this);
            text.Append(' ');
        }

        text.Append('}');
    }

    public void Visit(ReturnStatement statement)
    {
        text.Append("return");
        if (statement.Value is not null)
        {
            text.Append(' ');
            statement.Value.Accept(this);
        }

        text.Append(';');
    }

    public void Visit(VariableDeclaration declaration)
    {
        text.Append("let ").Append(declaration.Name).Append(": ").Append(FormatType(declaration.Type)).Append(" = ");
        declaration.InitialValue.Accept(this);
        text.Append(';');
    }

    public void Visit(ParameterDeclaration declaration)
    {
        text.Append(declaration.Name).Append(": ").Append(FormatType(declaration.Type));
    }

    public void Visit(FunctionDeclaration declaration)
    {
        text.Append("fn ").Append(declaration.Name).Append('(');
        PrintSeparated(declaration.Parameters, ", ");
        text.Append(')');
        if (declaration.ResultType is DataType resultType)
        {
            text.Append(": ").Append(FormatType(resultType));
        }

        text.Append(' ');
        declaration.Body.Accept(this);
    }

    private static string FormatType(DataType type)
    {
        return type switch
        {
            DataType.Int => "int",
            _ => throw new ArgumentException($"Неизвестный тип {type}", nameof(type)),
        };
    }

    private void PrintSeparated(IEnumerable<AstNode> nodes, string separator)
    {
        bool isFirst = true;
        foreach (AstNode node in nodes)
        {
            if (!isFirst)
            {
                text.Append(separator);
            }

            node.Accept(this);
            isFirst = false;
        }
    }
}