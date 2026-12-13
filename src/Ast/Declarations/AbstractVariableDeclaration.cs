namespace Ast.Declarations;

/// <summary>
///  Базовый класс для объявлений, которые вводят переменную: объявлений переменных и параметров функций.
/// </summary>
public abstract class AbstractVariableDeclaration : Declaration
{
    protected AbstractVariableDeclaration(string name, DataType type)
        : base(name)
    {
        Type = type;
    }

    public DataType Type { get; }
}