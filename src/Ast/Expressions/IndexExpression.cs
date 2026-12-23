namespace Ast.Expressions;

/// <summary>
///  Элемент массива с указанным индексом.
/// </summary>
public sealed class IndexExpression : Expression
{
    public IndexExpression(Expression target, Expression index)
    {
        Target = target;
        Index = index;
    }

    public Expression Target { get; }

    public Expression Index { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}