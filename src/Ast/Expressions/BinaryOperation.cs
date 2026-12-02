namespace Ast.Expressions;

/// <summary>
///  Бинарные арифметические операции.
/// </summary>
public enum BinaryOperation
{
    /// <summary>
    ///  Сложение <c>+</c>.
    /// </summary>
    Add,

    /// <summary>
    ///  Вычитание <c>-</c>.
    /// </summary>
    Subtract,

    /// <summary>
    ///  Умножение <c>*</c>.
    /// </summary>
    Multiply,

    /// <summary>
    ///  Деление <c>/</c> с округлением к нулю.
    /// </summary>
    Divide,

    /// <summary>
    ///  Остаток от деления <c>%</c>.
    /// </summary>
    Modulo,
}