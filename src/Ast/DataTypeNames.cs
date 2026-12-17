namespace Ast;

/// <summary>
///  Запись типов данных в тексте программы.
/// </summary>
public static class DataTypeNames
{
    public static string Of(DataType type)
    {
        return type switch
        {
            DataType.Int => "int",
            DataType.Float => "float",
            DataType.Bool => "bool",
            DataType.Str => "str",
            _ when ArrayTypes.ElementType(type) is DataType elementType => Of(elementType) + "[]",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип данных"),
        };
    }
}