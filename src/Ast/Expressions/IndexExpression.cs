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

    /// <summary>
    ///  Выражение, которое вычисляется первым и задаёт массив.
    /// </summary>
    public Expression Target { get; }

    /// <summary>
    ///  Индекс элемента, отсчитываемый от нуля.
    /// </summary>
    public Expression Index { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}