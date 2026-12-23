using Ast.Declarations;

namespace Semantics.Symbols;

/// <summary>
///  Таблица символов для одной лексической области видимости переменных.
///  Поиск имени начинается с текущей области и продолжается во внешних.
/// </summary>
internal sealed class VariableSymbols
{
    private readonly Dictionary<string, AbstractVariableDeclaration> variables = [];

    /// <summary>
    ///  Создаёт таблицу переменных для текущей области видимости.
    /// </summary>
    /// <param name="parent">Внешняя область видимости либо <c>null</c> для самой внешней области.</param>
    public VariableSymbols(VariableSymbols? parent)
    {
        Parent = parent;
    }

    public VariableSymbols? Parent { get; }

    /// <summary>
    ///  Объявляет переменную или параметр в текущей области видимости.
    /// </summary>
    /// <returns><c>false</c>, если имя уже объявлено в текущей области видимости.</returns>
    public bool TryDeclare(AbstractVariableDeclaration declaration)
    {
        return variables.TryAdd(declaration.Name, declaration);
    }

    /// <summary>
    ///  Возвращает объявление ближайшей видимой переменной с указанным именем либо <c>null</c>.
    /// </summary>
    public AbstractVariableDeclaration? Find(string name)
    {
        for (VariableSymbols? scope = this; scope is not null; scope = scope.Parent)
        {
            if (scope.variables.TryGetValue(name, out AbstractVariableDeclaration? declaration))
            {
                return declaration;
            }
        }

        return null;
    }
}