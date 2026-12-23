namespace Ast.Expressions;

/// <summary>
///  Литерал массива. Пустой литерал явно указывает тип элемента.
/// </summary>
public sealed class ArrayExpression : Expression
{
    public ArrayExpression(IReadOnlyList<Expression> elements, DataType? explicitElementType = null)
    {
        Elements = elements;
        ExplicitElementType = explicitElementType;
    }

    /// <summary>
    ///  Выражения элементов в порядке их записи в литерале.
    /// </summary>
    public IReadOnlyList<Expression> Elements { get; }

    /// <summary>
    ///  Тип элемента, указанный в пустом литерале, например <c>int[]</c>.
    ///  Для непустого литерала равен <c>null</c>, тип выводится по первому элементу.
    /// </summary>
    public DataType? ExplicitElementType { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}