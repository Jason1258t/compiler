namespace Ast.Declarations;

/// <summary>
///  Базовый класс для объявлений функций: пользовательских и встроенных.
/// </summary>
public abstract class AbstractFunctionDeclaration : Declaration
{
    protected AbstractFunctionDeclaration(string name, IReadOnlyList<ParameterDeclaration> parameters, DataType? resultType)
        : base(name)
    {
        Parameters = parameters;
        ResultType = resultType;
    }

    public IReadOnlyList<ParameterDeclaration> Parameters { get; }

    /// <summary>
    ///  Тип возвращаемого значения; <c>null</c>, если функция не возвращает значения.
    /// </summary>
    public DataType? ResultType { get; }
}