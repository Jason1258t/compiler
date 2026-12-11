using Ast.Attributes;

namespace Ast.Expressions;

/// <summary>
///  Базовый класс для узлов выражений.
///  Вычисление выражения даёт значение либо, для вызова функции без результата, не даёт значения.
/// </summary>
public abstract class Expression : AstNode
{
    private AstAttribute<DataType?> resultType;

    /// <summary>
    ///  Тип значения выражения; <c>null</c>, если выражение не возвращает значения.
    ///  Вычисляется при проверке семантики.
    /// </summary>
    public DataType? ResultType
    {
        get => resultType.Get();
        set => resultType.Set(value);
    }
}