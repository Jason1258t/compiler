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

    public IReadOnlyList<Expression> Elements { get; }

    public DataType? ExplicitElementType { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}