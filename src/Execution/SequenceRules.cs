namespace Execution;

/// <summary>
///  Правила длины и границ, общие для строк и массивов.
/// </summary>
public static class SequenceRules
{
    /// <summary>
    ///  Наибольшая длина строки (в кодовых единицах UTF-16) или массива, создаваемых операцией <c>+</c> и функцией <c>newArray</c>.
    ///  Без ограничения программа, удваивающая строку в цикле, аварийно завершает интерпретатор из-за нехватки памяти.
    /// </summary>
    public const int MaxLength = 10_000_000;

    /// <summary>
    ///  Проверяет, что <paramref name="count"/> элементов, начиная с позиции <paramref name="start"/>,
    ///  находятся в пределах последовательности длины <paramref name="length"/>.
    /// </summary>
    public static bool IsValidRange(int start, int count, int length)
    {
        return start >= 0 && start <= length && count >= 0 && count <= length - start;
    }

    /// <summary>
    ///  Проверяет, что длина создаваемой последовательности не превышает наибольшую.
    /// </summary>
    /// <param name="length">Длина последовательности; сумма двух длин может не помещаться в <see cref="int"/>.</param>
    /// <param name="error">Текст ошибки о превышении длины.</param>
    /// <exception cref="RuntimeException">Если последовательность слишком длинная.</exception>
    public static void CheckLength(long length, string error)
    {
        if (length > MaxLength)
        {
            throw new RuntimeException(error);
        }
    }
}