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
    public const string Abs = "abs";
    public const string Min = "min";
    public const string Max = "max";

    public static readonly IReadOnlyList<BuiltinFunction> All =
    [
        new(Print, [Procedure(DataType.Int), Procedure(DataType.Bool)]),
        new(PrintLine, [Procedure(DataType.Int), Procedure(DataType.Bool)]),
        new(ReadInt, [new BuiltinFunctionVariant([], DataType.Int)]),
        new(Abs, [new BuiltinFunctionVariant([DataType.Int], DataType.Int)]),
        new(Min, [new BuiltinFunctionVariant([DataType.Int], DataType.Int)], isVariadic: true),
        new(Max, [new BuiltinFunctionVariant([DataType.Int], DataType.Int)], isVariadic: true),
    ];

    /// <summary>
    ///  Вариант функции с одним параметром, которая не возвращает значения.
    /// </summary>
    private static BuiltinFunctionVariant Procedure(DataType parameterType)
    {
        return new BuiltinFunctionVariant([parameterType], ResultType: null);
    }
}