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

    /// <summary>
    ///  Массив целых чисел <c>int[]</c>.
    /// </summary>
    IntArray,

    /// <summary>
    ///  Массив чисел с плавающей точкой <c>float[]</c>.
    /// </summary>
    FloatArray,

    /// <summary>
    ///  Массив логических значений <c>bool[]</c>.
    /// </summary>
    BoolArray,

    /// <summary>
    ///  Массив строк <c>str[]</c>.
    /// </summary>
    StrArray,
}