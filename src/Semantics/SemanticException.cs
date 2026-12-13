namespace Semantics;

// Стандартные конструкторы не нужны: ошибка всегда содержит описание нарушенного правила.
#pragma warning disable RCS1194

/// <summary>
///  Ошибка семантики: программа нарушает правило семантики языка.
/// </summary>
public class SemanticException : Exception
{
    public SemanticException(string message)
        : base($"Семантическая ошибка: {message}")
    {
    }
}
#pragma warning restore RCS1194