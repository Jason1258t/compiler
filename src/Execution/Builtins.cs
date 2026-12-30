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
            { BuiltinFunctions.ReadFloat, ReadFloat },
            { BuiltinFunctions.Abs, arguments => Abs(arguments[0]) },
            { BuiltinFunctions.Min, Min },
            { BuiltinFunctions.Max, Max },
            { BuiltinFunctions.ToFloat, arguments => ToFloat(arguments[0]) },
            { BuiltinFunctions.ToInt, arguments => ToInt(arguments[0]) },
            { BuiltinFunctions.ToStr, arguments => Value.FromString(arguments[0].ToString()) },
            { BuiltinFunctions.ReadStr, arguments => Value.FromString(ReadLine()) },
            { BuiltinFunctions.Length, arguments => Length(arguments[0]) },
            { BuiltinFunctions.Slice, Slice },
            { BuiltinFunctions.NewArray, NewArray },
            { BuiltinFunctions.Substring, Substring },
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
        if (value.Type == DataType.Float)
        {
            return Value.FromFloat(Math.Abs(value.AsFloat()));
        }

        int number = value.AsInt();
        return number == int.MinValue
            ? throw new RuntimeException(RuntimeErrors.IntegerOverflow)
            : Value.FromInt(Math.Abs(number));
    }

    /// <summary>
    ///  Возвращает наименьшее из чисел одного типа.
    /// </summary>
    private static Value? Min(IReadOnlyList<Value> arguments)
    {
        return arguments[0].Type == DataType.Float
            ? Value.FromFloat(arguments.Min(argument => argument.AsFloat()))
            : Value.FromInt(arguments.Min(argument => argument.AsInt()));
    }

    /// <summary>
    ///  Возвращает наибольшее из чисел одного типа.
    /// </summary>
    private static Value? Max(IReadOnlyList<Value> arguments)
    {
        return arguments[0].Type == DataType.Float
            ? Value.FromFloat(arguments.Max(argument => argument.AsFloat()))
            : Value.FromInt(arguments.Max(argument => argument.AsInt()));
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
        return ParseInt(ReadLine());
    }

    private static Value ParseInt(string line)
    {
        if (!int.TryParse(line.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
        {
            throw new RuntimeException($"строка \"{line}\" не является целым числом");
        }

        return Value.FromInt(value);
    }

    private Value? ReadFloat(IReadOnlyList<Value> arguments)
    {
        return ParseFloat(ReadLine());
    }

    private static Value ParseFloat(string line)
    {
        if (!double.TryParse(line.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            || !double.IsFinite(value))
        {
            throw new RuntimeException($"строка \"{line}\" не является числом с плавающей точкой");
        }

        return Value.FromFloat(value);
    }

    private static Value Length(Value value)
    {
        return Value.FromInt(value.Type == DataType.Str ? StringOperations.Length(value.AsString()) : value.AsArray().Length);
    }

    private static Value? Slice(IReadOnlyList<Value> arguments)
    {
        Value source = arguments[0];
        Value[] items = ArrayOperations.Slice(source.AsArray(), arguments[1].AsInt(), arguments[2].AsInt());
        return Value.FromArray(source.Type, items);
    }

    private static Value? NewArray(IReadOnlyList<Value> arguments)
    {
        Value value = arguments[1];
        return Value.FromArray(ArrayTypes.Of(value.Type)!.Value, ArrayOperations.Create(arguments[0].AsInt(), value));
    }

    private static Value? Substring(IReadOnlyList<Value> arguments)
    {
        return Value.FromString(StringOperations.Substring(arguments[0].AsString(), arguments[1].AsInt(), arguments[2].AsInt()));
    }

    private static Value ToInt(Value value)
    {
        return value.Type == DataType.Str
            ? ParseInt(value.AsString())
            : Value.FromInt(FloatArithmetic.Truncate(value.AsFloat()));
    }

    private static Value ToFloat(Value value)
    {
        return value.Type == DataType.Str ? ParseFloat(value.AsString()) : Value.FromFloat(value.AsInt());
    }

    private string ReadLine()
    {
        return environment.ReadLine() ?? throw new RuntimeException("ввод закончился");
    }
}