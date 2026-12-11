namespace Ast.Declarations;

/// <summary>
///  Базовый класс для объявлений функций: пользовательских и встроенных.
/// </summary>
public abstract class AbstractFunctionDeclaration : Declaration
{
    protected AbstractFunctionDeclaration(string name)
        : base(name)
    {
    }
}