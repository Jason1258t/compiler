namespace Execution;

/// <summary>
///  Лексическая область видимости переменных.
///  Поиск имени начинается с текущей области и продолжается во внешних.
/// </summary>
internal sealed class VariableScope
{
    private readonly VariableScope? parent;
    private readonly Dictionary<string, Value> variables = [];

    /// <summary>
    ///  Создаёт область видимости переменных для выполнения программы.
    /// </summary>
    /// <param name="parent">Внешняя область видимости либо <c>null</c> для самой внешней области.</param>
    public VariableScope(VariableScope? parent)
    {
        this.parent = parent;
    }

    /// <summary>
    ///  Объявляет переменную в текущей области видимости.
    /// </summary>
    /// <remarks>Повторное объявление исключено проверкой семантики.</remarks>
    public void Define(string name, Value value)
    {
        if (!variables.TryAdd(name, value))
        {
            throw new InvalidOperationException($"Переменная '{name}' уже объявлена");
        }
    }

    /// <summary>
    ///  Возвращает значение ближайшей видимой переменной с указанным именем.
    /// </summary>
    /// <remarks>Обращение к необъявленной переменной исключено проверкой семантики.</remarks>
    public Value Get(string name)
    {
        return FindDeclaringScope(name).variables[name];
    }

    /// <summary>
    ///  Присваивает значение ближайшей видимой переменной с указанным именем.
    /// </summary>
    /// <remarks>Обращение к необъявленной переменной исключено проверкой семантики.</remarks>
    public void Assign(string name, Value value)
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

        throw new InvalidOperationException($"Переменная '{name}' не объявлена");
    }
}