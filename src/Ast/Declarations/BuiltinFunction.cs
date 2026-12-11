namespace Ast.Declarations;

/// <summary>
///  Объявление встроенной функции: имя, параметры и тип результата.
///  Встроенная функция не входит в AST программы, поэтому посетитель к ней не применяется.
/// </summary>
public sealed class BuiltinFunction : AbstractFunctionDeclaration
{
    public BuiltinFunction(
        string name,
        IReadOnlyList<ParameterDeclaration> parameters,
        DataType? resultType,
        bool isVariadic = false
    )
        : base(name, parameters, resultType)
    {
        IsVariadic = isVariadic;
    }

    /// <summary>
    ///  Принимает ли функция произвольное число аргументов.
    ///  Такая функция получает не меньше аргументов, чем у неё параметров, а лишние аргументы имеют тип последнего параметра.
    /// </summary>
    public bool IsVariadic { get; }

    public override void Accept(IAstVisitor visitor)
    {
        throw new InvalidOperationException($"Посетитель не применяется к встроенной функции '{Name}'");
    }
}