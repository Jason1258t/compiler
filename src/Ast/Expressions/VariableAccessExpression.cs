namespace Ast.Expressions;

/// <summary>
///  Чтение значения переменной по имени.
/// </summary>
public sealed class VariableAccessExpression : Expression
{
    public VariableAccessExpression(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}