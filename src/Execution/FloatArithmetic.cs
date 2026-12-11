namespace Execution;

/// <summary>
///  Арифметические операции над числами с плавающей точкой с проверкой деления на ноль и переполнения.
///  Результат операции всегда конечен: бесконечность и NaN заменяются на ошибку выполнения.
/// </summary>
public static class FloatArithmetic
{
    public static double Add(double left, double right)
    {
        return CheckFinite(left + right);
    }

    public static double Subtract(double left, double right)
    {
        return CheckFinite(left - right);
    }

    public static double Multiply(double left, double right)
    {
        return CheckFinite(left * right);
    }

    public static double Divide(double left, double right)
    {
        if (right == 0.0)
        {
            throw new RuntimeException(RuntimeErrors.DivisionByZero);
        }

        return CheckFinite(left / right);
    }

    /// <summary>
    ///  Отбрасывает дробную часть числа, округляя его к нулю.
    /// </summary>
    /// <exception cref="RuntimeException">Если результат не помещается в 32-битное целое со знаком.</exception>
    public static int Truncate(double value)
    {
        double truncated = Math.Truncate(value);
        if (truncated < int.MinValue || truncated > int.MaxValue)
        {
            throw new RuntimeException(RuntimeErrors.IntegerOverflow);
        }

        return (int)truncated;
    }

    private static double CheckFinite(double result)
    {
        return double.IsFinite(result) ? result : throw new RuntimeException(RuntimeErrors.FloatOverflow);
    }
}