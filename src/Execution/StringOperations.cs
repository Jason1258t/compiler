using System.Runtime.CompilerServices;
using System.Text;

namespace Execution;

/// <summary>
///  Операции над неизменяемыми строками UTF-16 с индексами в кодовых точках Unicode.
/// </summary>
public static class StringOperations
{
    // Ключи слабые, поэтому индекс не продлевает время жизни строки.
    private static readonly ConditionalWeakTable<string, CodePointIndex> Indices = new();

    /// <summary>
    ///  Возвращает число кодовых точек Unicode в строке.
    /// </summary>
    public static int Length(string text)
    {
        return GetIndex(text).Length;
    }

    /// <summary>
    ///  Соединяет две строки в новую строку.
    /// </summary>
    /// <exception cref="RuntimeException">Если результат превышает наибольшую длину строки.</exception>
    public static string Concat(string left, string right)
    {
        SequenceRules.CheckLength((long)left.Length + right.Length, "превышена наибольшая длина строки");
        return left + right;
    }

    /// <summary>
    ///  Возвращает подстроку из <paramref name="length"/> кодовых точек начиная с позиции <paramref name="start"/>.
    ///  Позиции отсчитываются от нуля. В конце строки допустима только пустая подстрока.
    /// </summary>
    /// <exception cref="RuntimeException">Если границы подстроки выходят за пределы строки.</exception>
    public static string Substring(string text, int start, int length)
    {
        CodePointIndex index = GetIndex(text);
        if (!SequenceRules.IsValidRange(start, length, index.Length))
        {
            throw new RuntimeException("границы подстроки выходят за пределы строки");
        }

        return text[index.Offset(text, start)..index.Offset(text, start + length)];
    }

    private static CodePointIndex GetIndex(string text)
    {
        return Indices.GetValue(text, static value => new CodePointIndex(value));
    }

    /// <summary>
    ///  Сопоставляет позиции кодовых точек со смещениями в UTF-16.
    ///  Для строк без суррогатных пар позиции и смещения совпадают.
    /// </summary>
    private sealed class CodePointIndex
    {
        private const int Step = 64;
        private readonly int[]? offsets;

        public CodePointIndex(string text)
        {
            if (!text.AsSpan().ContainsAnyInRange('\uD800', '\uDBFF'))
            {
                Length = text.Length;
                return;
            }

            // Для строк с суррогатными парами запоминаем начало каждого блока кодовых точек.
            offsets = new int[(text.Length / Step) + 1];
            int offset = 0;
            foreach (Rune rune in text.EnumerateRunes())
            {
                offset += rune.Utf16SequenceLength;
                Length++;
                if (Length % Step == 0)
                {
                    offsets[Length / Step] = offset;
                }
            }
        }

        public int Length { get; }

        /// <summary>
        ///  Возвращает смещение в исходной строке для проверенной позиции, включая конец строки.
        /// </summary>
        public int Offset(string text, int position)
        {
            if (offsets is null)
            {
                return position;
            }

            int offset = offsets[position / Step];
            for (int remaining = position % Step; remaining > 0; remaining--)
            {
                offset += char.IsSurrogatePair(text, offset) ? 2 : 1;
            }

            return offset;
        }
    }
}