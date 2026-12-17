namespace Ast;

/// <summary>
///  Типы данных языка DotScript.
/// </summary>
public enum DataType
{
    /// <summary>
    ///  32-битное целое число со знаком.
    /// </summary>
    Int,

    /// <summary>
    ///  64-битное число с плавающей точкой IEEE 754.
    /// </summary>
    Float,

    /// <summary>
    ///  Логическое значение: <c>true</c> или <c>false</c>.
    /// </summary>
    Bool,

    /// <summary>
    ///  Неизменяемая строка Unicode.
    /// </summary>
    Str,

    IntArray,
    FloatArray,
    BoolArray,
    StrArray,
}