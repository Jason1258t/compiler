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
        text.Append(expression.Value switch
        {
            string value => System.Text.Json.JsonSerializer.Serialize(value),
            bool flag => flag ? "true" : "false",
            double number => number.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
            object value => value,
        });
    }

    public void Visit(ArrayExpression expression)
    {
        if (expression.ExplicitElementType is DataType elementType)
        {
            text.Append(DataTypeNames.Of(elementType));
        }

        text.Append('[');
        for (int i = 0; i < expression.Elements.Count; i++)
        {
            if (i > 0)
            {
                text.Append(", ");
            }

            expression.Elements[i].Accept(this);
        }

        text.Append(']');
    }

    public void Visit(IndexExpression expression)
    {
        expression.Target.Accept(this);
        text.Append('[');
        expression.Index.Accept(this);
        text.Append(']');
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

    public void Visit(ElementAssignmentExpression expression)
    {
        text.Append('(');
        expression.Element.Accept(this);
        text.Append(" = ");
        expression.Value.Accept(this);
        text.Append(')');
    }

    public void Visit(UnaryOperationExpression expression)
    {
        text.Append('(').Append(OperationSymbols.Of(expression.Operation));
        expression.Operand.Accept(this);
        text.Append(')');
    }

    public void Visit(BinaryOperationExpression expression)
    {
        string operation = OperationSymbols.Of(expression.Operation);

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

    public void Visit(IfStatement statement)
    {
        text.Append("if (");
        statement.Condition.Accept(this);
        text.Append(") ");
        statement.ThenBranch.Accept(this);
        if (statement.ElseBranch is not null)
        {
            text.Append(" else ");
            statement.ElseBranch.Accept(this);
        }
    }

    public void Visit(WhileStatement statement)
    {
        text.Append("while (");
        statement.Condition.Accept(this);
        text.Append(") ");
        statement.Body.Accept(this);
    }

    public void Visit(ForStatement statement)
    {
        text.Append("for (");
        statement.Initializer?.Accept(this);
        if (statement.Initializer is not ExpressionStatement and not DeclarationStatement { Declaration: VariableDeclaration })
        {
            text.Append(';');
        }

        text.Append(' ');
        statement.Condition.Accept(this);
        text.Append(';');
        if (statement.Step is not null)
        {
            text.Append(' ');
            statement.Step.Accept(this);
        }

        text.Append(") ");
        statement.Body.Accept(this);
    }

    public void Visit(BreakStatement statement)
    {
        text.Append("break;");
    }

    public void Visit(ContinueStatement statement)
    {
        text.Append("continue;");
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
        return DataTypeNames.Of(type);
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