using Ast;

namespace Semantics;

/// <summary>
///  Тексты ошибок семантики.
/// </summary>
public static class SemanticErrors
{
    public static string UndeclaredVariable(string name)
    {
        return $"переменная '{name}' не объявлена";
    }

    public static string DuplicateVariable(string name)
    {
        return $"переменная '{name}' уже объявлена";
    }

    public static string DuplicateParameter(string functionName, string name)
    {
        return $"параметр '{name}' функции '{functionName}' уже объявлен";
    }

    public static string UndeclaredFunction(string name)
    {
        return $"функция '{name}' не объявлена";
    }

    public static string DuplicateFunction(string name)
    {
        return $"функция '{name}' уже объявлена";
    }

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

    /// <summary>
    ///  Сообщение о выражении, тип которого не совпадает с ожидаемым.
    /// </summary>
    /// <param name="expected">Ожидаемый тип.</param>
    /// <param name="actual">Тип выражения либо <c>null</c>, если выражение не возвращает значения.</param>
    public static string TypeMismatch(DataType expected, DataType? actual)
    {
        string actualText = actual is { } type ? $"значение типа {FormatType(type)}" : "выражение без значения";
        return $"ожидалось значение типа {FormatType(expected)}, получено {actualText}";
    }

    public static string UnexpectedReturnValue(string functionName)
    {
        return $"функция '{functionName}' не должна возвращать значение";
    }

    public static string MissingReturnValue(string functionName, DataType resultType)
    {
        return $"функция '{functionName}' должна возвращать значение типа {FormatType(resultType)}";
    }

    public static string MissingReturn(string functionName)
    {
        return $"функция '{functionName}' может завершиться без возврата значения";
    }

    private static string FormatArgumentCount(string functionName, string expected, int actual)
    {
        return $"функция '{functionName}' ожидает аргументов: {expected}, передано: {actual}";
    }

    private static string FormatType(DataType type)
    {
        return type switch
        {
            DataType.Int => "int",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип данных"),
        };
    }
}