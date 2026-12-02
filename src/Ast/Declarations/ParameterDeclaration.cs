namespace Ast.Declarations;

/// <summary>
///  Объявление параметра функции.
/// </summary>
public sealed class ParameterDeclaration : Declaration
{
    public ParameterDeclaration(string name, DataType type)
        : base(name)
    {
        Type = type;
    }

    public DataType Type { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}