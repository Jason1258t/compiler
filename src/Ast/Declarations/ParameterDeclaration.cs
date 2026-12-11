namespace Ast.Declarations;

/// <summary>
///  Объявление параметра функции.
/// </summary>
public sealed class ParameterDeclaration : AbstractVariableDeclaration
{
    public ParameterDeclaration(string name, DataType type)
        : base(name, type)
    {
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}