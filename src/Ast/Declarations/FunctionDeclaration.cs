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
        : base(name)
    {
        Parameters = parameters;
        ResultType = resultType;
        Body = body;
    }

    public IReadOnlyList<ParameterDeclaration> Parameters { get; }

    /// <summary>
    ///  Тип возвращаемого значения; <c>null</c>, если функция не возвращает значения.
    /// </summary>
    public DataType? ResultType { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}