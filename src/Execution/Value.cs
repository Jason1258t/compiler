using System.Globalization;

using Ast;

namespace Execution;

/// <summary>
///  Значение одного из типов данных языка, вычисляемое при выполнении программы.
/// </summary>
public readonly record struct Value
{
    private readonly int intValue;
    private readonly double floatValue;
    private readonly bool boolValue;
    private readonly string? stringValue;
    private readonly Value[]? arrayValue;

    private Value(
        DataType type,
        int intValue = 0,
        double floatValue = 0.0,
        bool boolValue = false,
        string? stringValue = null,
        Value[]? arrayValue = null
    )
    {
        Type = type;
        this.intValue = intValue;
        this.floatValue = floatValue;
        this.boolValue = boolValue;
        this.stringValue = stringValue;
        this.arrayValue = arrayValue;
    }

    public DataType Type { get; }

    public static Value FromInt(int value)
    {
        return new Value(DataType.Int, intValue: value);
    }

    public static Value FromFloat(double value)
    {
        return new Value(DataType.Float, floatValue: value);
    }

    public static Value FromString(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Value(DataType.Str, stringValue: value);
    }

    public static Value FromBool(bool value)
    {
        return new Value(DataType.Bool, boolValue: value);
    }

    /// <exception cref="InvalidOperationException">Если значение имеет другой тип.</exception>
    public int AsInt()
    {
        CheckType(DataType.Int);
        return intValue;
    }

    /// <exception cref="InvalidOperationException">Если значение имеет другой тип.</exception>
    public double AsFloat()
    {
        CheckType(DataType.Float);
        return floatValue;
    }

    /// <exception cref="InvalidOperationException">Если значение имеет другой тип.</exception>
    public bool AsBool()
    {
        CheckType(DataType.Bool);
        return boolValue;
    }

    /// <exception cref="InvalidOperationException">Если значение имеет другой тип.</exception>
    public string AsString()
    {
        CheckType(DataType.Str);
        return stringValue!;
    }

    /// <summary>
    ///  Возвращает запись значения, которую выводят функции <c>print</c> и <c>println</c>.
    /// </summary>
    public override string ToString()
    {
        return Type switch
        {
            DataType.Int => intValue.ToString(CultureInfo.InvariantCulture),
            DataType.Float => FormatFloat(floatValue),
            DataType.Bool => boolValue ? "true" : "false",
            DataType.Str => stringValue!,
            _ => throw new InvalidOperationException($"Неизвестный тип значения {Type}"),
        };
    }

    /// <summary>
    ///  Создаёт значение, которое ссылается на переданное хранилище элементов, не копируя его.
    /// </summary>
    internal static Value FromArray(DataType type, Value[] items)
    {
        return new Value(type, arrayValue: items);
    }

    /// <summary>
    ///  Возвращает хранилище элементов массива, общее для всех ссылок на этот массив.
    /// </summary>
    /// <exception cref="InvalidOperationException">Если значение не является массивом.</exception>
    internal Value[] AsArray()
    {
        return arrayValue ?? throw new InvalidOperationException($"Ожидался массив, получено значение типа {Type}");
    }

    /// <summary>
    ///  Возвращает кратчайшую запись числа, по которой однозначно восстанавливается его значение.
    ///  Запись без дробной части и экспоненты дополняется частью <c>.0</c>, чтобы отличаться от целого числа.
    /// </summary>
    private static string FormatFloat(double value)
    {
        string text = value.ToString("R", CultureInfo.InvariantCulture);
        return text.Any(c => c is '.' or 'E') ? text : text + ".0";
    }

    private void CheckType(DataType expected)
    {
        if (Type != expected)
        {
            throw new InvalidOperationException($"Ожидалось значение типа {expected}, получено значение типа {Type}");
        }
    }
}