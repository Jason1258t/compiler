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
    private readonly Dictionary<string, Func<IReadOnlyList<int>, int?>> functions;

    public Builtins(IEnvironment environment)
    {
        this.environment = environment;
        functions = new Dictionary<string, Func<IReadOnlyList<int>, int?>>
        {
            { BuiltinFunctions.Print, Print },
            { BuiltinFunctions.PrintLine, PrintLine },
            { BuiltinFunctions.ReadInt, ReadInt },
            { BuiltinFunctions.Abs, arguments => Abs(arguments[0]) },
            { BuiltinFunctions.Min, arguments => arguments.Min() },
            { BuiltinFunctions.Max, arguments => arguments.Max() },
        };
    }

    /// <summary>
    ///  Вызывает встроенную функцию.
    ///  Возвращает результат функции либо <c>null</c>, если функция не возвращает значения.
    /// </summary>
    /// <exception cref="RuntimeException">Если вызов завершился ошибкой.</exception>
    public int? Call(string name, IReadOnlyList<int> arguments)
    {
        if (!functions.TryGetValue(name, out Func<IReadOnlyList<int>, int?>? function))
        {
            throw new InvalidOperationException($"Нет реализации встроенной функции '{name}'");
        }

        return function(arguments);
    }

    private static int Abs(int value)
    {
        return value == int.MinValue ? throw new RuntimeException(RuntimeErrors.IntegerOverflow) : Math.Abs(value);
    }

    private static string Format(int value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    private int? Print(IReadOnlyList<int> arguments)
    {
        environment.Write(Format(arguments[0]));
        return null;
    }

    private int? PrintLine(IReadOnlyList<int> arguments)
    {
        environment.Write(Format(arguments[0]) + "\n");
        return null;
    }

    private int? ReadInt(IReadOnlyList<int> arguments)
    {
        string line = environment.ReadLine() ?? throw new RuntimeException("ввод закончился");
        if (!int.TryParse(line.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
        {
            throw new RuntimeException($"строка \"{line}\" не является целым числом");
        }

        return value;
    }
}