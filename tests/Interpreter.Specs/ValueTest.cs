using System.Runtime.CompilerServices;

using Execution;

using Xunit;

namespace Interpreter.Specs;

public class ValueTest
{
    [Fact]
    public void Array_element_fits_in_24_bytes()
    {
        int actual = Unsafe.SizeOf<Value>();

        Assert.InRange(actual, 1, 24);
    }

    [Theory]
    [MemberData(nameof(GetImplicitConversionsData))]
    public void Shared_storage_does_not_allow_implicit_conversions(Value value, Func<Value, object> convert)
    {
        Exception? exception = Record.Exception(() => convert(value));

        Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [MemberData(nameof(GetIntegersData))]
    public void Integer_value_preserves_precision(int expected)
    {
        Value value = Value.FromInt(expected);

        int actual = value.AsInt();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Float_value_preserves_precision()
    {
        Value value = Value.FromFloat(double.MaxValue);

        double actual = value.AsFloat();

        Assert.Equal(double.MaxValue, actual);
    }

    [Fact]
    public void Float_value_preserves_sign_of_zero()
    {
        Value value = Value.FromFloat(-0.0);

        double actual = value.AsFloat();

        Assert.True(double.IsNegative(actual));
    }

    [Theory]
    [MemberData(nameof(GetValuesOfDifferentTypesData))]
    public void Values_of_different_types_are_not_equal(Value left, Value right)
    {
        bool areEqual = left.Equals(right);

        Assert.False(areEqual);
    }

    [Fact]
    public void Strings_are_compared_by_content()
    {
        Value left = Value.FromString("abc");
        Value right = Value.FromString(new string(['a', 'b', 'c']));

        bool areEqual = left.Equals(right);

        Assert.True(areEqual);
    }

    public static TheoryData<Value, Func<Value, object>> GetImplicitConversionsData()
    {
        return new TheoryData<Value, Func<Value, object>>
        {
            { Value.FromInt(1), value => value.AsFloat() },
            { Value.FromFloat(1), value => value.AsInt() },
            { Value.FromInt(1), value => value.AsBool() },
            { Value.FromBool(true), value => value.AsString() },
        };
    }

    public static TheoryData<int> GetIntegersData()
    {
        return new TheoryData<int>
        {
            int.MinValue,
            int.MaxValue,
        };
    }

    public static TheoryData<Value, Value> GetValuesOfDifferentTypesData()
    {
        return new TheoryData<Value, Value>
        {
            { Value.FromBool(true), Value.FromInt(1) },
            { Value.FromInt(1), Value.FromFloat(1) },
        };
    }
}