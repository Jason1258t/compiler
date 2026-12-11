using Ast.Attributes;
using Ast.Declarations;

namespace Ast.Expressions;

/// <summary>
///  Присваивание значения переменной. Значение выражения присваивания — присвоенное значение.
/// </summary>
public sealed class AssignmentExpression : Expression
{
    private AstAttribute<AbstractVariableDeclaration> variable;

    public AssignmentExpression(string variableName, Expression value)
    {
        VariableName = variableName;
        Value = value;
    }

    public string VariableName { get; }

    public Expression Value { get; }

    /// <summary>
    ///  Объявление переменной или параметра, которым присваивается значение. Вычисляется при проверке семантики.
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