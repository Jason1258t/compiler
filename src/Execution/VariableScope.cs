namespace Execution;

/// <summary>
///  Лексическая область видимости переменных.
///  Поиск имени начинается с текущей области и продолжается во внешних.
/// </summary>
internal sealed class VariableScope
{
    private readonly VariableScope? parent;
    private readonly Dictionary<string, int> variables = [];

    /// <param name="parent">Внешняя область видимости либо <c>null</c> для самой внешней области.</param>
    public VariableScope(VariableScope? parent)
    {
        this.parent = parent;
    }

    /// <summary>
    ///  Объявляет переменную в текущей области видимости.
    /// </summary>
    /// <exception cref="RuntimeException">Если переменная с таким именем уже объявлена в этой области.</exception>
    public void Define(string name, int value)
    {
        if (!variables.TryAdd(name, value))
        {
            throw new RuntimeException($"переменная '{name}' уже объявлена");
        }
    }

    /// <summary>
    ///  Возвращает значение ближайшей видимой переменной с указанным именем.
    /// </summary>
    /// <exception cref="RuntimeException">Если переменная не объявлена.</exception>
    public int Get(string name)
    {
        return FindDeclaringScope(name).variables[name];
    }

    /// <summary>
    ///  Присваивает значение ближайшей видимой переменной с указанным именем.
    /// </summary>
    /// <exception cref="RuntimeException">Если переменная не объявлена.</exception>
    public void Assign(string name, int value)
    {
        FindDeclaringScope(name).variables[name] = value;
    }

    private VariableScope FindDeclaringScope(string name)
    {
        for (VariableScope? scope = this; scope is not null; scope = scope.parent)
        {
            if (scope.variables.ContainsKey(name))
            {
                return scope;
            }
        }

        throw new RuntimeException($"переменная '{name}' не объявлена");
    }
}