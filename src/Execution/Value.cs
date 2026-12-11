using System.Globalization;

using Ast;

namespace Execution;

/// <summary>
///  Значение одного из типов данных языка, вычисляемое при выполнении программы.
/// </summary>
public readonly record struct Value
{
    private readonly int intValue;
    private readonly bool boolValue;

    private Value(DataType type, int intValue = 0, bool boolValue = false)
    {
        Type = type;
        this.intValue = intValue;
        this.boolValue = boolValue;
    }

    public DataType Type { get; }

    public static Value FromInt(int value)
    {
        return new Value(DataType.Int, intValue: value);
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
    public bool AsBool()
    {
        CheckType(DataType.Bool);
        return boolValue;
    }

    /// <summary>
    ///  Возвращает запись значения, которую выводят функции <c>print</c> и <c>println</c>.
    /// </summary>
    public override string ToString()
    {
        return Type switch
        {
            DataType.Int => intValue.ToString(CultureInfo.InvariantCulture),
            DataType.Bool => boolValue ? "true" : "false",
            _ => throw new InvalidOperationException($"Неизвестный тип значения {Type}"),
        };
    }

    private void CheckType(DataType expected)
    {
        if (Type != expected)
        {
            throw new InvalidOperationException($"Ожидалось значение типа {expected}, получено значение типа {Type}");
        }
    }
}