namespace Execution;

/// <summary>
///  Тексты ошибок выполнения, которые возникают в нескольких местах интерпретатора.
/// </summary>
public static class RuntimeErrors
{
    public const string IntegerOverflow = "переполнение целого числа";

    public const string FloatOverflow = "переполнение числа с плавающей точкой";

    public const string DivisionByZero = "деление на ноль";
}