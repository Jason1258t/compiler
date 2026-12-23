using System.Text;

using Execution;

using Xunit;

namespace Interpreter.Specs;

public class StringOperationsTest
{
    [Fact]
    public void Substring_crosses_several_index_blocks()
    {
        string prefix = new('я', 63);
        string middle = string.Concat(Enumerable.Repeat("🙂a", 65));
        string text = prefix + middle + "𐐀";

        Assert.Equal(194, StringOperations.Length(text));
        Assert.Equal(middle, StringOperations.Substring(text, 63, 130));
        Assert.Equal("𐐀", StringOperations.Substring(text, 193, 1));
        Assert.Throws<RuntimeException>(() => StringOperations.Substring(text, 193, int.MaxValue));
    }

    [Theory]
    [MemberData(nameof(GetIndexingPatternsData))]
    public void Repeated_indexing_uses_code_points(string pattern)
    {
        string text = string.Concat(Enumerable.Repeat(pattern, 1024));
        int index = 0;
        foreach (Rune rune in text.EnumerateRunes())
        {
            Assert.Equal(4096, StringOperations.Length(text));
            Assert.Equal(rune.ToString(), StringOperations.Substring(text, index, 1));
            index++;
        }

        Assert.Equal(string.Empty, StringOperations.Substring(text, index, 0));
        Assert.Throws<RuntimeException>(() => StringOperations.Substring(text, index, 1));
    }

    public static TheoryData<string> GetIndexingPatternsData()
    {
        return new TheoryData<string>
        {
            "Я界é",
            "🙂Я𐐀🙂",
        };
    }
}