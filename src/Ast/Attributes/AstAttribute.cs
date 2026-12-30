using System.Runtime.CompilerServices;

namespace Ast.Attributes;

/// <summary>
///  Вычисляемый атрибут узла AST.
///  Значение записывается один раз при проверке семантики, после чего доступно только для чтения.
/// </summary>
/// <typeparam name="T">Тип значения атрибута.</typeparam>
public struct AstAttribute<T>
{
    private T value;
    private bool isInitialized;

    /// <summary>
    ///  Возвращает вычисленное значение атрибута.
    /// </summary>
    /// <exception cref="InvalidOperationException">Если значение атрибута ещё не записано.</exception>
    public readonly T Get([CallerMemberName] string? attributeName = null)
    {
        if (!isInitialized)
        {
            throw new InvalidOperationException($"Значение атрибута {attributeName} ещё не вычислено");
        }

        return value;
    }

    /// <summary>
    ///  Записывает результат вычисления атрибута.
    /// </summary>
    /// <exception cref="InvalidOperationException">Если значение атрибута уже записано.</exception>
    public void Set(T newValue, [CallerMemberName] string? attributeName = null)
    {
        if (isInitialized)
        {
            throw new InvalidOperationException($"Значение атрибута {attributeName} уже вычислено");
        }

        value = newValue;
        isInitialized = true;
    }
}