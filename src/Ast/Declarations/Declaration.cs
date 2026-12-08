namespace Ast.Declarations;

/// <summary>
///  Базовый класс для узлов объявлений: каждое объявление вводит имя.
/// </summary>
public abstract class Declaration : AstNode
{
    protected Declaration(string name)
    {
        Name = name;
    }

    public string Name { get; }
}