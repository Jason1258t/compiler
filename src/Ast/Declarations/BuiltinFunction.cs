namespace Ast.Declarations;

/// <summary>
///  Объявление встроенной функции: имя и один или несколько вариантов с разными типами параметров.
///  Все варианты имеют одинаковое число параметров.
///  Встроенная функция не входит в AST программы, поэтому посетитель к ней не применяется.
/// </summary>
public sealed class BuiltinFunction : AbstractFunctionDeclaration
{
    public BuiltinFunction(string name, IReadOnlyList<BuiltinFunctionVariant> variants, bool isVariadic = false)
        : base(name)
    {
        Variants = variants;
        IsVariadic = isVariadic;
    }

    public IReadOnlyList<BuiltinFunctionVariant> Variants { get; }

    /// <summary>
    ///  Принимает ли функция произвольное число аргументов.
    ///  Такая функция получает не меньше аргументов, чем у неё параметров, а лишние аргументы имеют тип последнего параметра.
    /// </summary>
    public bool IsVariadic { get; }

    /// <summary>
    ///  Число параметров; для функции с переменным числом аргументов — минимальное число аргументов.
    /// </summary>
    public int ParameterCount => Variants[0].ParameterTypes.Count;

    /// <summary>
    ///  Возвращает тип параметра, которому соответствует аргумент с указанным номером.
    /// </summary>
    public static DataType GetParameterType(BuiltinFunctionVariant variant, int argumentIndex)
    {
        IReadOnlyList<DataType> types = variant.ParameterTypes;
        return types[Math.Min(argumentIndex, types.Count - 1)];
    }

    /// <summary>
    ///  Находит вариант, типы параметров которого совпадают с типами аргументов, либо возвращает <c>null</c>.
    /// </summary>
    public BuiltinFunctionVariant? FindVariant(IReadOnlyList<DataType> argumentTypes)
    {
        return Variants.FirstOrDefault(variant => argumentTypes
            .Select((type, index) => type == GetParameterType(variant, index))
            .All(isMatch => isMatch));
    }

    public override void Accept(IAstVisitor visitor)
    {
        throw new InvalidOperationException($"Посетитель не применяется к встроенной функции '{Name}'");
    }
}