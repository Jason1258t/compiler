using Ast.Expressions;

namespace Ast.Declarations;

/// <summary>
///  Объявление переменной с типом и обязательным начальным значением.
/// </summary>
public sealed class VariableDeclaration : Declaration
{
    public VariableDeclaration(string name, DataType type, Expression initialValue)
        : base(name)
    {
        Type = type;
        InitialValue = initialValue;
    }

    public DataType Type { get; }

    public Expression InitialValue { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}