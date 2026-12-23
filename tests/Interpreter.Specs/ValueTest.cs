using System.Runtime.CompilerServices;

using Execution;

using Xunit;

namespace Interpreter.Specs;

public class ValueTest
{
    [Fact]
    public void Array_element_fits_in_24_bytes()
    {
        Assert.InRange(Unsafe.SizeOf<Value>(), 1, 24);
    }

    [Fact]
    public void Shared_storage_does_not_allow_implicit_conversions()
    {
        Assert.Throws<InvalidOperationException>(() => Value.FromInt(1).AsFloat());
        Assert.Throws<InvalidOperationException>(() => Value.FromFloat(1).AsInt());
        Assert.Throws<InvalidOperationException>(() => Value.FromInt(1).AsBool());
        Assert.Throws<InvalidOperationException>(() => Value.FromBool(true).AsString());
    }

    [Fact]
    public void Scalar_values_preserve_type_and_precision()
    {
        Assert.Equal(int.MinValue, Value.FromInt(int.MinValue).AsInt());
        Assert.Equal(int.MaxValue, Value.FromInt(int.MaxValue).AsInt());
        Assert.Equal(double.MaxValue, Value.FromFloat(double.MaxValue).AsFloat());
        Assert.True(double.IsNegative(Value.FromFloat(-0.0).AsFloat()));
        Assert.NotEqual(Value.FromBool(true), Value.FromInt(1));
        Assert.NotEqual(Value.FromInt(1), Value.FromFloat(1));
        Assert.Equal(Value.FromString("abc"), Value.FromString(new string(['a', 'b', 'c'])));
    }
}