using System.Globalization;

using Ast;

namespace Execution;

/// <summary>
///  Значение одного из типов данных языка, вычисляемое при выполнении программы.
/// </summary>
public readonly record struct Value
{
    // double точно представляет любое 32-битное целое. Для bool используются 0 и 1.
    private readonly double number;

    // Ссылка на строку или общее хранилище элементов массива. Для чисел и логических значений равна null.
    private readonly object? reference;

    private Value(DataType type, double number = 0, object? reference = null)
    {
        Type = type;
        this.number = number;
        this.reference = reference;
    }

    public DataType Type { get; }

    public static Value FromInt(int value)
    {
        return new Value(DataType.Int, value);
    }

    public static Value FromFloat(double value)
    {
        return new Value(DataType.Float, value);
    }

    /// <summary>
    ///  Создаёт строковое значение без копирования строки.
    /// </summary>
    /// <exception cref="ArgumentNullException">Если строка равна <c>null</c>.</exception>
    public static Value FromString(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Value(DataType.Str, reference: value);
    }

    public static Value FromBool(bool value)
    {
        return new Value(DataType.Bool, value ? 1 : 0);
    }

    /// <summary>
    ///  Возвращает целое число.
    /// </summary>
    /// <exception cref="InvalidOperationException">Если значение имеет другой тип.</exception>
    public int AsInt()
    {
        CheckType(DataType.Int);
        return (int)number;
    }

    /// <summary>
    ///  Возвращает число с плавающей точкой.
    /// </summary>
    /// <exception cref="InvalidOperationException">Если значение имеет другой тип.</exception>
    public double AsFloat()
    {
        CheckType(DataType.Float);
        return number;
    }

    /// <summary>
    ///  Возвращает логическое значение.
    /// </summary>
    /// <exception cref="InvalidOperationException">Если значение имеет другой тип.</exception>
    public bool AsBool()
    {
        CheckType(DataType.Bool);
        return number != 0;
    }

    /// <summary>
    ///  Возвращает строку.
    /// </summary>
    /// <exception cref="InvalidOperationException">Если значение имеет другой тип.</exception>
    public string AsString()
    {
        CheckType(DataType.Str);
        return (string)reference!;
    }

    /// <summary>
    ///  Возвращает запись значения, которую выводят функции <c>print</c> и <c>println</c>.
    /// </summary>
    public override string ToString()
    {
        return Type switch
        {
            DataType.Int => ((int)number).ToString(CultureInfo.InvariantCulture),
            DataType.Float => FormatFloat(number),
            DataType.Bool => number != 0 ? "true" : "false",
            DataType.Str => (string)reference!,
            _ => throw new InvalidOperationException($"Неизвестный тип значения {Type}"),
        };
    }

    /// <summary>
    ///  Создаёт значение, которое ссылается на переданное хранилище элементов, не копируя его.
    /// </summary>
    internal static Value FromArray(DataType type, Value[] items)
    {
        return new Value(type, reference: items);
    }

    /// <summary>
    ///  Возвращает хранилище элементов массива, общее для всех ссылок на этот массив.
    /// </summary>
    /// <exception cref="InvalidOperationException">Если значение не является массивом.</exception>
    internal Value[] AsArray()
    {
        return reference as Value[] ?? throw new InvalidOperationException($"Ожидался массив, получено значение типа {Type}");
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