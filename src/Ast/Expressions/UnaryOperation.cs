namespace Ast.Expressions;

/// <summary>
///  Унарные операции.
/// </summary>
public enum UnaryOperation
{
    /// <summary>
    ///  Смена знака <c>-</c>.
    /// </summary>
    Minus,

    /// <summary>
    ///  Логическое отрицание <c>!</c>.
    /// </summary>
    LogicalNot,
}