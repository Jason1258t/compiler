namespace Execution;

/// <summary>
///  Операции над изменяемыми массивами.
///  Значение массива — ссылка на хранилище элементов: запись элемента видна через все ссылки на тот же массив.
///  Создание, соединение и срез всегда возвращают новый массив.
/// </summary>
internal static class ArrayOperations
{
    private const string ArrayTooLong = "превышена наибольшая длина массива";

    /// <summary>
    ///  Создаёт массив из <paramref name="count"/> элементов, равных <paramref name="value"/>.
    /// </summary>
    /// <exception cref="RuntimeException">Если длина отрицательна или превышает наибольшую длину массива.</exception>
    public static Value[] Create(int count, Value value)
    {
        if (count < 0)
        {
            throw new RuntimeException("длина массива не может быть отрицательной");
        }

        SequenceRules.CheckLength(count, ArrayTooLong);

        Value[] items = new Value[count];
        Array.Fill(items, value);
        return items;
    }

    /// <summary>
    ///  Возвращает элемент массива.
    /// </summary>
    /// <exception cref="RuntimeException">Если индекс выходит за пределы массива.</exception>
    public static Value GetElement(Value[] items, int index)
    {
        CheckIndex(items, index);
        return items[index];
    }

    /// <summary>
    ///  Записывает значение в существующий элемент массива.
    /// </summary>
    /// <exception cref="RuntimeException">Если индекс выходит за пределы массива.</exception>
    public static void SetElement(Value[] items, int index, Value value)
    {
        CheckIndex(items, index);
        items[index] = value;
    }

    /// <summary>
    ///  Соединяет два массива в новый массив.
    /// </summary>
    /// <exception cref="RuntimeException">Если результат превышает наибольшую длину массива.</exception>
    public static Value[] Concat(Value[] left, Value[] right)
    {
        SequenceRules.CheckLength((long)left.Length + right.Length, ArrayTooLong);
        return [.. left, .. right];
    }

    /// <summary>
    ///  Копирует часть массива в новый массив.
    /// </summary>
    /// <exception cref="RuntimeException">Если границы среза выходят за пределы массива.</exception>
    public static Value[] Slice(Value[] items, int start, int count)
    {
        if (!SequenceRules.IsValidRange(start, count, items.Length))
        {
            throw new RuntimeException("границы среза выходят за пределы массива");
        }

        return items.AsSpan(start, count).ToArray();
    }

    private static void CheckIndex(Value[] items, int index)
    {
        if (index < 0 || index >= items.Length)
        {
            throw new RuntimeException("индекс выходит за пределы массива");
        }
    }
}