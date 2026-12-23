using Ast.Declarations;

namespace Ast;

/// <summary>
///  Объявления встроенных функций языка DotScript.
/// </summary>
public static class BuiltinFunctions
{
    public const string Print = "print";
    public const string PrintLine = "println";
    public const string ReadInt = "readInt";
    public const string ReadFloat = "readFloat";
    public const string Abs = "abs";
    public const string Min = "min";
    public const string Max = "max";
    public const string ToFloat = "toFloat";
    public const string ToInt = "toInt";
    public const string ToStr = "toStr";
    public const string ReadStr = "readStr";
    public const string Length = "len";
    public const string Substring = "substring";
    public const string Slice = "slice";
    public const string NewArray = "newArray";

    public static readonly IReadOnlyList<BuiltinFunction> All =
    [
        new(Print, [Procedure(DataType.Int), Procedure(DataType.Float), Procedure(DataType.Bool), Procedure(DataType.Str)]),
        new(PrintLine, [Procedure(DataType.Int), Procedure(DataType.Float), Procedure(DataType.Bool), Procedure(DataType.Str)]),
        new(ReadInt, [new BuiltinFunctionVariant([], DataType.Int)]),
        new(ReadFloat, [new BuiltinFunctionVariant([], DataType.Float)]),
        new(Abs, [Numeric(DataType.Int), Numeric(DataType.Float)]),
        new(Min, [Numeric(DataType.Int), Numeric(DataType.Float)], isVariadic: true),
        new(Max, [Numeric(DataType.Int), Numeric(DataType.Float)], isVariadic: true),
        new(ToFloat, [new BuiltinFunctionVariant([DataType.Int], DataType.Float), new([DataType.Str], DataType.Float)]),
        new(ToInt, [new BuiltinFunctionVariant([DataType.Float], DataType.Int), new([DataType.Str], DataType.Int)]),
        new(ToStr, [new BuiltinFunctionVariant([DataType.Int], DataType.Str), new([DataType.Float], DataType.Str)]),
        new(ReadStr, [new BuiltinFunctionVariant([], DataType.Str)]),
        new(Length, [new BuiltinFunctionVariant([DataType.Str], DataType.Int), .. ArrayVariants().Select(LengthVariant)]),
        new(Slice, [.. ArrayVariants().Select(SliceVariant)]),
        new(NewArray, [.. ArrayVariants().Select(NewArrayVariant)]),
        new(Substring, [new BuiltinFunctionVariant([DataType.Str, DataType.Int, DataType.Int], DataType.Str)]),
    ];

    /// <summary>
    ///  Вариант функции с одним параметром, которая не возвращает значения.
    /// </summary>
    private static BuiltinFunctionVariant Procedure(DataType parameterType)
    {
        return new BuiltinFunctionVariant([parameterType], ResultType: null);
    }

    /// <summary>
    ///  Вариант числовой функции с одним параметром, тип результата которой совпадает с типом параметра.
    /// </summary>
    private static BuiltinFunctionVariant Numeric(DataType type)
    {
        return new BuiltinFunctionVariant([type], type);
    }

    /// <summary>
    ///  Перечисляет типы массивов, для которых объявляются варианты встроенных функций.
    /// </summary>
    private static IEnumerable<DataType> ArrayVariants()
    {
        return Enum.GetValues<DataType>().Where(type => ArrayTypes.ElementType(type) is not null);
    }

    /// <summary>
    ///  Вариант <c>len</c> для массива указанного типа.
    /// </summary>
    private static BuiltinFunctionVariant LengthVariant(DataType type)
    {
        return new BuiltinFunctionVariant([type], DataType.Int);
    }

    /// <summary>
    ///  Вариант <c>slice</c>, возвращающий массив того же типа, что и первый аргумент.
    /// </summary>
    private static BuiltinFunctionVariant SliceVariant(DataType type)
    {
        return new BuiltinFunctionVariant([type, DataType.Int, DataType.Int], type);
    }

    /// <summary>
    ///  Вариант <c>newArray</c> для заданного типа результата. Второй аргумент задаёт значение элемента.
    /// </summary>
    private static BuiltinFunctionVariant NewArrayVariant(DataType type)
    {
        return new BuiltinFunctionVariant([DataType.Int, ArrayTypes.ElementType(type)!.Value], type);
    }
}