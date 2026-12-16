using System.Text;

namespace Execution;

/// <summary>
///  Операции над неизменяемыми строками UTF-16 с индексами в кодовых точках Unicode.
/// </summary>
public static class StringOperations
{
    public static int Length(string text)
    {
        int length = 0;
        foreach (Rune rune in text.EnumerateRunes())
        {
            length++;
        }

        return length;
    }

    public static string Substring(string text, int start, int length)
    {
        int count = Length(text);
        if (start < 0 || start > count || length < 0 || length > count - start)
        {
            throw new RuntimeException("границы подстроки выходят за пределы строки");
        }

        int index = 0;
        int offset = 0;
        int startOffset = 0;
        foreach (Rune rune in text.EnumerateRunes())
        {
            if (index == start)
            {
                startOffset = offset;
            }

            if (index == start + length)
            {
                break;
            }

            offset += rune.Utf16SequenceLength;
            index++;
        }

        // Начало на конце строки допустимо только для пустой подстроки.
        return start == count ? string.Empty : text[startOffset..offset];
    }
}