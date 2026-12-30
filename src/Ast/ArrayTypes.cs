namespace Ast;

/// <summary>
///  Соответствие между типом одномерного массива и типом его элементов.
/// </summary>
public static class ArrayTypes
{
    /// <summary>
    ///  Возвращает тип элемента массива или <c>null</c>, если передан скалярный тип.
    /// </summary>
    public static DataType? ElementType(DataType type)
    {
        return type switch
        {
            DataType.IntArray => DataType.Int,
            DataType.FloatArray => DataType.Float,
            DataType.BoolArray => DataType.Bool,
            DataType.StrArray => DataType.Str,
            _ => null,
        };
    }

    /// <summary>
    ///  Возвращает тип массива с указанным типом элемента. Для вложенного массива возвращает <c>null</c>.
    /// </summary>
    public static DataType? Of(DataType elementType)
    {
        return elementType switch
        {
            DataType.Int => DataType.IntArray,
            DataType.Float => DataType.FloatArray,
            DataType.Bool => DataType.BoolArray,
            DataType.Str => DataType.StrArray,
            _ => null,
        };
    }
}