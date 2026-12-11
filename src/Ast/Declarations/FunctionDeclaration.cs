using Ast.Statements;

namespace Ast.Declarations;

/// <summary>
///  Объявление пользовательской функции.
/// </summary>
public sealed class FunctionDeclaration : AbstractFunctionDeclaration
{
    public FunctionDeclaration(
        string name,
        IReadOnlyList<ParameterDeclaration> parameters,
        DataType? resultType,
        BlockStatement body
    )
        : base(name, parameters, resultType)
    {
        Body = body;
    }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}