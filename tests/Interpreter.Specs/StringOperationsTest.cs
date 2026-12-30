using System.Text;

using Execution;

using Xunit;

namespace Interpreter.Specs;

public class StringOperationsTest
{
    [Fact]
    public void Length_counts_code_points_in_several_index_blocks()
    {
        string text = GetTextWithSeveralIndexBlocks();

        int actual = StringOperations.Length(text);

        Assert.Equal(194, actual);
    }

    [Theory]
    [MemberData(nameof(GetSubstringsData))]
    public void Substring_uses_code_points(string text, int start, int length, string expected)
    {
        string actual = StringOperations.Substring(text, start, length);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(GetInvalidRangesData))]
    public void Substring_rejects_range_outside_of_text(string text, int start, int length)
    {
        Exception? exception = Record.Exception(() => StringOperations.Substring(text, start, length));

        Assert.IsType<RuntimeException>(exception);
    }

    [Theory]
    [MemberData(nameof(GetIndexingPatternsData))]
    public void Repeated_indexing_uses_code_points(string pattern)
    {
        string text = RepeatPattern(pattern);
        List<(int Length, string Symbol)> expected = [.. text.EnumerateRunes().Select(rune => (4096, rune.ToString()))];

        List<(int Length, string Symbol)> actual = [];
        for (int i = 0; i < expected.Count; i++)
        {
            actual.Add((StringOperations.Length(text), StringOperations.Substring(text, i, 1)));
        }

        Assert.Equal(expected, actual);
    }

    public static TheoryData<string, int, int, string> GetSubstringsData()
    {
        string text = GetTextWithSeveralIndexBlocks();

        return new TheoryData<string, int, int, string>
        {
            { text, 63, 130, string.Concat(Enumerable.Repeat("🙂a", 65)) },
            { text, 193, 1, "𐐀" },
            { RepeatPattern("Я界é"), 4096, 0, string.Empty },
            { RepeatPattern("🙂Я𐐀🙂"), 4096, 0, string.Empty },
        };
    }

    public static TheoryData<string, int, int> GetInvalidRangesData()
    {
        return new TheoryData<string, int, int>
        {
            { GetTextWithSeveralIndexBlocks(), 193, int.MaxValue },
            { RepeatPattern("Я界é"), 4096, 1 },
            { RepeatPattern("🙂Я𐐀🙂"), 4096, 1 },
        };
    }

    public static TheoryData<string> GetIndexingPatternsData()
    {
        return new TheoryData<string>
        {
            "Я界é",
            "🙂Я𐐀🙂",
        };
    }

    private static string GetTextWithSeveralIndexBlocks()
    {
        return new string('я', 63) + string.Concat(Enumerable.Repeat("🙂a", 65)) + "𐐀";
    }

    private static string RepeatPattern(string pattern)
    {
        return string.Concat(Enumerable.Repeat(pattern, 1024));
    }
}