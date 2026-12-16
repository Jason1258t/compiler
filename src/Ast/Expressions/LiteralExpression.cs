namespace Ast.Expressions;

/// <summary>
///  Литерал: значение, записанное в тексте программы.
/// </summary>
public sealed class LiteralExpression : Expression
{
    public LiteralExpression(int value)
    {
        Type = DataType.Int;
        Value = value;
    }

    public LiteralExpression(double value)
    {
        Type = DataType.Float;
        Value = value;
    }

    public LiteralExpression(bool value)
    {
        Type = DataType.Bool;
        Value = value;
    }

    public LiteralExpression(string value)
    {
        Type = DataType.Str;
        Value = value;
    }

    /// <summary>
    ///  Тип литерала.
    /// </summary>
    public DataType Type { get; }

    /// <summary>
    ///  Значение литерала: <see cref="int"/> для <see cref="DataType.Int"/>, <see cref="double"/> для <see cref="DataType.Float"/>,
    ///  <see cref="bool"/> для <see cref="DataType.Bool"/>, <see cref="string"/> для <see cref="DataType.Str"/>.
    /// </summary>
    public object Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}