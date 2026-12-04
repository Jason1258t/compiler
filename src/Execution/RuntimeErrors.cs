namespace Execution;

/// <summary>
///  Тексты ошибок выполнения, которые возникают в нескольких местах интерпретатора.
/// </summary>
public static class RuntimeErrors
{
    public const string IntegerOverflow = "переполнение целого числа";

    /// <summary>
    ///  Сообщение о вызове функции с числом аргументов, отличным от числа её параметров.
    /// </summary>
    public static string ArgumentCountMismatch(string functionName, int expected, int actual)
    {
        return FormatArgumentCount(functionName, $"{expected}", actual);
    }

    /// <summary>
    ///  Сообщение о вызове функции с переменным числом аргументов, которой передано меньше аргументов, чем нужно.
    /// </summary>
    public static string TooFewArguments(string functionName, int minimum, int actual)
    {
        return FormatArgumentCount(functionName, $"не менее {minimum}", actual);
    }

    private static string FormatArgumentCount(string functionName, string expected, int actual)
    {
        return $"функция '{functionName}' ожидает аргументов: {expected}, передано: {actual}";
    }
}