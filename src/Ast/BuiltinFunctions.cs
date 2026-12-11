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
        new(Print, [new ParameterDeclaration("x", DataType.Int)], resultType: null),
        new(PrintLine, [new ParameterDeclaration("x", DataType.Int)], resultType: null),
        new(ReadInt, [], DataType.Int),
        new(Abs, [new ParameterDeclaration("x", DataType.Int)], DataType.Int),
        new(Min, [new ParameterDeclaration("x", DataType.Int)], DataType.Int, isVariadic: true),
        new(Max, [new ParameterDeclaration("x", DataType.Int)], DataType.Int, isVariadic: true),
    ];
}