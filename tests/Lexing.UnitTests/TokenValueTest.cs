using Xunit;

namespace Lexing.UnitTests;

public class TokenValueTest
{
    /// <summary>
    ///  Число знаков после запятой, до которого округляются числа с плавающей точкой при сравнении.
    /// </summary>
    private const int FloatPrecision = 10;

    [Theory]
    [MemberData(nameof(GetIntegerValuesData))]
    public void Can_convert_integer_value_to_int(int expected)
    {
        TokenValue value = new(expected);

        int actual = value.ToInt();

        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(GetStringRepresentationsData))]
    public void Can_convert_value_to_string(TokenValue value, string expected)
    {
        string actual = value.ToString();

        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(GetFloatValuesData))]
    public void Can_convert_float_value_to_double(double expected)
    {
        TokenValue value = new(expected);

        double actual = value.ToDouble();

        Assert.Equal(expected, actual, FloatPrecision);
    }

    [Fact]
    public void Throws_when_converting_integer_value_to_double()
    {
        TokenValue value = new(42);

        Exception? exception = Record.Exception(() => value.ToDouble());

        InvalidOperationException invalidOperation = Assert.IsType<InvalidOperationException>(exception);
        Assert.Equal("Значение \"42\" не является числом с плавающей точкой", invalidOperation.Message);
    }

    [Fact]
    public void Throws_when_converting_string_value_to_int()
    {
        TokenValue value = new("42");

        Exception? exception = Record.Exception(() => value.ToInt());

        InvalidOperationException invalidOperation = Assert.IsType<InvalidOperationException>(exception);
        Assert.Equal("Значение \"42\" не является целым числом", invalidOperation.Message);
    }

    public static TheoryData<int> GetIntegerValuesData()
    {
        return new TheoryData<int>
        {
            0,
            42,
            int.MaxValue,
        };
    }

    public static TheoryData<double> GetFloatValuesData()
    {
        return new TheoryData<double>
        {
            0.0,
            1.5,
            double.MaxValue,
        };
    }

    public static TheoryData<TokenValue, string> GetStringRepresentationsData()
    {
        return new TheoryData<TokenValue, string>
        {
            { new TokenValue(0), "0" },
            { new TokenValue(2147483647), "2147483647" },
            { new TokenValue(1.5), "1.5" },
            { new TokenValue(0.1), "0.1" },
            { new TokenValue("text"), "text" },
            { new TokenValue(string.Empty), string.Empty },
        };
    }
}