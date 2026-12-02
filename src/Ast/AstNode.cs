namespace Ast;

/// <summary>
///  Базовый класс для всех узлов абстрактного синтаксического дерева.
/// </summary>
public abstract class AstNode
{
    /// <summary>
    ///  Применяет посетителя к узлу: вызывает метод посетителя, соответствующий типу узла.
    /// </summary>
    public abstract void Accept(IAstVisitor visitor);
}