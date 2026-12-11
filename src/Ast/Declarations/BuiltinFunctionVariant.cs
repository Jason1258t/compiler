namespace Ast.Declarations;

/// <summary>
///  Вариант встроенной функции: типы параметров и тип результата.
/// </summary>
/// <param name="ParameterTypes">Типы параметров.</param>
/// <param name="ResultType">Тип результата; <c>null</c>, если функция не возвращает значения.</param>
public sealed record BuiltinFunctionVariant(IReadOnlyList<DataType> ParameterTypes, DataType? ResultType);