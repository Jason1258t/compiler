using Ast;
using Ast.Expressions;

namespace Semantics.Passes;

/// <summary>
///  Проверки типов, общие для нескольких проходов.
/// </summary>
internal static class TypeRules
{
    /// <summary>
    ///  Проверяет, что выражение возвращает значение ожидаемого типа.
    /// </summary>
    /// <exception cref="SemanticException">Если тип выражения отличается от ожидаемого или выражение не возвращает значения.</exception>
    public static void Expect(Expression expression, DataType expected)
    {
        if (expression.ResultType != expected)
        {
            throw new SemanticException(SemanticErrors.TypeMismatch(expected, expression.ResultType));
        }
    }

    /// <summary>
    ///  Проверяет, что выражение возвращает значение, и возвращает тип этого значения.
    /// </summary>
    /// <exception cref="SemanticException">Если выражение не возвращает значения.</exception>
    public static DataType ExpectValue(Expression expression)
    {
        return expression.ResultType ?? throw new SemanticException(SemanticErrors.MissingValue());
    }
}