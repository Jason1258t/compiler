using Ast;
using Ast.Declarations;
using Ast.Expressions;

namespace Semantics.Passes;

/// <summary>
///  Вычисляет тип каждого выражения: атрибут <see cref="Expression.ResultType"/>.
///  Проверяет, что операция применима к типам операндов,
///  и выбирает вариант встроенной функции по типам аргументов.
/// </summary>
public sealed class ResolveTypesPass : AbstractPass
{
    public override void Visit(LiteralExpression expression)
    {
        base.Visit(expression);
        expression.ResultType = expression.Type;
    }

    public override void Visit(ArrayExpression expression)
    {
        base.Visit(expression);
        DataType elementType = expression.ExplicitElementType ?? TypeRules.ExpectValue(expression.Elements[0]);
        expression.ResultType = ArrayTypes.Of(elementType)
            ?? throw new SemanticException(SemanticErrors.NonScalarArrayElement());

        foreach (Expression element in expression.Elements)
        {
            TypeRules.Expect(element, elementType);
        }
    }

    public override void Visit(IndexExpression expression)
    {
        base.Visit(expression);
        DataType targetType = TypeRules.ExpectValue(expression.Target);
        expression.ResultType = ArrayTypes.ElementType(targetType)
            ?? throw new SemanticException(SemanticErrors.NotIndexable(targetType));
        TypeRules.Expect(expression.Index, DataType.Int);
    }

    public override void Visit(VariableAccessExpression expression)
    {
        base.Visit(expression);
        expression.ResultType = expression.Variable.Type;
    }

    public override void Visit(AssignmentExpression expression)
    {
        base.Visit(expression);
        expression.ResultType = expression.Variable.Type;
    }

    public override void Visit(ElementAssignmentExpression expression)
    {
        base.Visit(expression);
        expression.ResultType = expression.Element.ResultType;
    }

    public override void Visit(UnaryOperationExpression expression)
    {
        base.Visit(expression);

        DataType operandType = TypeRules.ExpectValue(expression.Operand);
        expression.ResultType = GetResultType(expression.Operation, operandType)
            ?? throw new SemanticException(SemanticErrors.InvalidOperand(expression.Operation, operandType));
    }

    public override void Visit(BinaryOperationExpression expression)
    {
        base.Visit(expression);

        DataType leftType = TypeRules.ExpectValue(expression.Left);
        DataType rightType = TypeRules.ExpectValue(expression.Right);
        expression.ResultType = GetResultType(expression.Operation, leftType, rightType)
            ?? throw new SemanticException(SemanticErrors.InvalidOperands(expression.Operation, leftType, rightType));
    }

    public override void Visit(FunctionCallExpression expression)
    {
        base.Visit(expression);
        expression.ResultType = expression.Function switch
        {
            FunctionDeclaration function => function.ResultType,
            BuiltinFunction builtin => ResolveVariant(builtin, expression.Arguments).ResultType,
            _ => throw new InvalidOperationException($"Неизвестный вид функции {expression.Function.GetType()}"),
        };
    }

    /// <summary>
    ///  Возвращает тип результата унарной операции либо <c>null</c>, если операция не применима к типу операнда.
    /// </summary>
    private static DataType? GetResultType(UnaryOperation operation, DataType operandType)
    {
        return (operation, operandType) switch
        {
            (UnaryOperation.Minus, DataType.Int or DataType.Float) => operandType,
            (UnaryOperation.LogicalNot, DataType.Bool) => DataType.Bool,
            _ => null,
        };
    }

    /// <summary>
    ///  Возвращает тип результата бинарной операции либо <c>null</c>, если операция не применима к типам операндов.
    /// </summary>
    private static DataType? GetResultType(BinaryOperation operation, DataType leftType, DataType rightType)
    {
        bool areSameNumeric = leftType == rightType && leftType is DataType.Int or DataType.Float;
        return operation switch
        {
            BinaryOperation.Add
                when leftType == rightType && (leftType == DataType.Str || ArrayTypes.ElementType(leftType) is not null) => leftType,
            BinaryOperation.Add or BinaryOperation.Subtract or BinaryOperation.Multiply or BinaryOperation.Divide
                when areSameNumeric => leftType,
            BinaryOperation.Modulo
                when leftType == DataType.Int && rightType == DataType.Int => DataType.Int,
            BinaryOperation.Less or BinaryOperation.LessOrEqual or BinaryOperation.Greater or BinaryOperation.GreaterOrEqual
                when areSameNumeric => DataType.Bool,
            BinaryOperation.Equal or BinaryOperation.NotEqual
                when leftType == rightType && ArrayTypes.ElementType(leftType) is null => DataType.Bool,
            BinaryOperation.LogicalAnd or BinaryOperation.LogicalOr
                when leftType == DataType.Bool && rightType == DataType.Bool => DataType.Bool,
            _ => null,
        };
    }

    /// <summary>
    ///  Выбирает вариант встроенной функции, типы параметров которого совпадают с типами аргументов.
    /// </summary>
    private static BuiltinFunctionVariant ResolveVariant(BuiltinFunction function, IReadOnlyList<Expression> arguments)
    {
        // Единственный вариант задаёт ожидаемый тип каждого аргумента.
        if (function.Variants.Count == 1)
        {
            BuiltinFunctionVariant variant = function.Variants[0];
            for (int i = 0; i < arguments.Count; i++)
            {
                TypeRules.Expect(arguments[i], BuiltinFunction.GetParameterType(variant, i));
            }

            return variant;
        }

        DataType[] argumentTypes = [.. arguments.Select(TypeRules.ExpectValue)];
        return function.FindVariant(argumentTypes)
            ?? throw new SemanticException(SemanticErrors.NoMatchingVariant(function.Name, argumentTypes));
    }
}