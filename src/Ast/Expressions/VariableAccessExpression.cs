using Ast.Attributes;
using Ast.Declarations;

namespace Ast.Expressions;

/// <summary>
///  Чтение значения переменной по имени.
/// </summary>
public sealed class VariableAccessExpression : Expression
{
    private AstAttribute<AbstractVariableDeclaration> variable;

    public VariableAccessExpression(string name)
    {
        Name = name;
    }

    public string Name { get; }

    /// <summary>
    ///  Объявление переменной или параметра, которое обозначает имя. Вычисляется при проверке семантики.
    /// </summary>
    public AbstractVariableDeclaration Variable
    {
        get => variable.Get();
        set => variable.Set(value);
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}