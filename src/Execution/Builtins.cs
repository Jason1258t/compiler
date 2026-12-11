using System.Globalization;

using Ast;

namespace Execution;

/// <summary>
///  Реализация встроенных функций языка DotScript.
///  Число и типы аргументов проверяются при проверке семантики, поэтому здесь не проверяются.
/// </summary>
public class Builtins
{
    private readonly IEnvironment environment;
    private readonly Dictionary<string, Func<IReadOnlyList<Value>, Value?>> functions;

    public Builtins(IEnvironment environment)
    {
        this.environment = environment;
        functions = new Dictionary<string, Func<IReadOnlyList<Value>, Value?>>
        {
            { BuiltinFunctions.Print, Print },
            { BuiltinFunctions.PrintLine, PrintLine },
            { BuiltinFunctions.ReadInt, ReadInt },
            { BuiltinFunctions.Abs, arguments => Abs(arguments[0]) },
            { BuiltinFunctions.Min, arguments => Value.FromInt(arguments.Min(argument => argument.AsInt())) },
            { BuiltinFunctions.Max, arguments => Value.FromInt(arguments.Max(argument => argument.AsInt())) },
        };
    }

    /// <summary>
    ///  Вызывает встроенную функцию.
    ///  Возвращает результат функции либо <c>null</c>, если функция не возвращает значения.
    /// </summary>
    /// <exception cref="RuntimeException">Если вызов завершился ошибкой.</exception>
    public Value? Call(string name, IReadOnlyList<Value> arguments)
    {
        if (!functions.TryGetValue(name, out Func<IReadOnlyList<Value>, Value?>? function))
        {
            throw new InvalidOperationException($"Нет реализации встроенной функции '{name}'");
        }

        return function(arguments);
    }

    private static Value Abs(Value value)
    {
        int number = value.AsInt();
        return number == int.MinValue
            ? throw new RuntimeException(RuntimeErrors.IntegerOverflow)
            : Value.FromInt(Math.Abs(number));
    }

    private Value? Print(IReadOnlyList<Value> arguments)
    {
        environment.Write(arguments[0].ToString());
        return null;
    }

    private Value? PrintLine(IReadOnlyList<Value> arguments)
    {
        environment.Write(arguments[0] + "\n");
        return null;
    }

    private Value? ReadInt(IReadOnlyList<Value> arguments)
    {
        string line = environment.ReadLine() ?? throw new RuntimeException("ввод закончился");
        if (!int.TryParse(line.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
        {
            throw new RuntimeException($"строка \"{line}\" не является целым числом");
        }

        return Value.FromInt(value);
    }
}