namespace Ast.Expressions;

/// <summary>
///  Литерал целого числа.
/// </summary>
public sealed class LiteralExpression : Expression
{
    public LiteralExpression(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}