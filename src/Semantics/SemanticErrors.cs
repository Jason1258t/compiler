using Ast;
using Ast.Expressions;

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
        string actualText = actual is { } type ? $"значение типа {DataTypeNames.Of(type)}" : "выражение без значения";
        return $"ожидалось значение типа {DataTypeNames.Of(expected)}, получено {actualText}";
    }

    /// <summary>
    ///  Сообщение о выражении без значения там, где нужно значение любого типа.
    /// </summary>
    public static string MissingValue()
    {
        return "ожидалось значение, получено выражение без значения";
    }

    public static string InvalidOperand(UnaryOperation operation, DataType operandType)
    {
        return $"операция '{OperationSymbols.Of(operation)}' не применима к значению типа {DataTypeNames.Of(operandType)}";
    }

    public static string InvalidOperands(BinaryOperation operation, DataType leftType, DataType rightType)
    {
        return $"операция '{OperationSymbols.Of(operation)}' не применима к значениям типов "
            + $"{DataTypeNames.Of(leftType)} и {DataTypeNames.Of(rightType)}";
    }

    public static string NonScalarArrayElement()
    {
        return "элементы массива должны иметь скалярный тип";
    }

    /// <summary>
    ///  Сообщение об индексации значения, которое не является массивом.
    /// </summary>
    public static string NotIndexable(DataType targetType)
    {
        return $"индексация требует массив, получено значение типа {DataTypeNames.Of(targetType)}";
    }

    /// <summary>
    ///  Сообщение о вызове встроенной функции, ни один вариант которой не подходит к типам аргументов.
    /// </summary>
    public static string NoMatchingVariant(string functionName, IEnumerable<DataType> argumentTypes)
    {
        return $"функция '{functionName}' не принимает аргументы типов {string.Join(", ", argumentTypes.Select(DataTypeNames.Of))}";
    }

    public static string UnexpectedReturnValue(string functionName)
    {
        return $"функция '{functionName}' не должна возвращать значение";
    }

    public static string MissingReturnValue(string functionName, DataType resultType)
    {
        return $"функция '{functionName}' должна возвращать значение типа {DataTypeNames.Of(resultType)}";
    }

    public static string MissingReturn(string functionName)
    {
        return $"функция '{functionName}' может завершиться без возврата значения";
    }

    /// <summary>
    ///  Сообщение об инструкции <c>break</c> или <c>continue</c> вне цикла.
    /// </summary>
    public static string OutsideLoop(string statementName)
    {
        return $"инструкция {statementName} допускается только внутри цикла";
    }

    public static string NestingTooDeep()
    {
        return "слишком глубокая вложенность";
    }

    private static string FormatArgumentCount(string functionName, string expected, int actual)
    {
        return $"функция '{functionName}' ожидает аргументов: {expected}, передано: {actual}";
    }
}