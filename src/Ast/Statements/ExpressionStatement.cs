using Ast.Expressions;

namespace Ast.Statements;

/// <summary>
///  Инструкция, которая вычисляет выражение и отбрасывает его значение.
/// </summary>
public sealed class ExpressionStatement : Statement
{
    public ExpressionStatement(Expression expression)
    {
        Expression = expression;
    }

    public Expression Expression { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}