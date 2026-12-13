namespace Ast.Expressions;

/// <summary>
///  Запись операций в тексте программы.
/// </summary>
public static class OperationSymbols
{
    public static string Of(UnaryOperation operation)
    {
        return operation switch
        {
            UnaryOperation.Minus => "-",
            UnaryOperation.LogicalNot => "!",
            _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Неизвестная унарная операция"),
        };
    }

    public static string Of(BinaryOperation operation)
    {
        return operation switch
        {
            BinaryOperation.Add => "+",
            BinaryOperation.Subtract => "-",
            BinaryOperation.Multiply => "*",
            BinaryOperation.Divide => "/",
            BinaryOperation.Modulo => "%",
            BinaryOperation.Less => "<",
            BinaryOperation.LessOrEqual => "<=",
            BinaryOperation.Greater => ">",
            BinaryOperation.GreaterOrEqual => ">=",
            BinaryOperation.Equal => "==",
            BinaryOperation.NotEqual => "!=",
            BinaryOperation.LogicalAnd => "&&",
            BinaryOperation.LogicalOr => "||",
            _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Неизвестная бинарная операция"),
        };
    }
}