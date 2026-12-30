namespace Ast.Expressions;

/// <summary>
///  Присваивание значения элементу массива. Значение выражения присваивания — присвоенное значение.
/// </summary>
public sealed class ElementAssignmentExpression : Expression
{
    public ElementAssignmentExpression(IndexExpression element, Expression value)
    {
        Element = element;
        Value = value;
    }

    /// <summary>
    ///  Изменяемый элемент: массив и индекс.
    /// </summary>
    public IndexExpression Element { get; }

    /// <summary>
    ///  Правая часть присваивания. Вычисляется после массива и индекса.
    /// </summary>
    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}