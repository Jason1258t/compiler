namespace Ast.Expressions;

/// <summary>
///  Бинарные операции.
/// </summary>
public enum BinaryOperation
{
    /// <summary>
    ///  Сложение чисел, конкатенация строк или соединение массивов <c>+</c>.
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

    /// <summary>
    ///  Сравнение «меньше» <c>&lt;</c>.
    /// </summary>
    Less,

    /// <summary>
    ///  Сравнение «меньше или равно» <c>&lt;=</c>.
    /// </summary>
    LessOrEqual,

    /// <summary>
    ///  Сравнение «больше» <c>&gt;</c>.
    /// </summary>
    Greater,

    /// <summary>
    ///  Сравнение «больше или равно» <c>&gt;=</c>.
    /// </summary>
    GreaterOrEqual,

    /// <summary>
    ///  Проверка на равенство <c>==</c>.
    /// </summary>
    Equal,

    /// <summary>
    ///  Проверка на неравенство <c>!=</c>.
    /// </summary>
    NotEqual,

    /// <summary>
    ///  Логическое И <c>&amp;&amp;</c> с вычислением по короткой схеме.
    /// </summary>
    LogicalAnd,

    /// <summary>
    ///  Логическое ИЛИ <c>||</c> с вычислением по короткой схеме.
    /// </summary>
    LogicalOr,
}