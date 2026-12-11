using Ast;
using Ast.Expressions;

namespace Semantics.Passes;

/// <summary>
///  Вычисляет тип каждого выражения: атрибут <see cref="Expression.ResultType"/>.
///  Проверяет, что операнды арифметических операций имеют тип <c>int</c>.
/// </summary>
public sealed class ResolveTypesPass : AbstractPass
{
    public override void Visit(LiteralExpression expression)
    {
        base.Visit(expression);
        expression.ResultType = DataType.Int;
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

    public override void Visit(UnaryMinusExpression expression)
    {
        base.Visit(expression);
        TypeRules.Expect(expression.Operand, DataType.Int);
        expression.ResultType = DataType.Int;
    }

    public override void Visit(BinaryOperationExpression expression)
    {
        base.Visit(expression);
        TypeRules.Expect(expression.Left, DataType.Int);
        TypeRules.Expect(expression.Right, DataType.Int);
        expression.ResultType = DataType.Int;
    }

    public override void Visit(FunctionCallExpression expression)
    {
        base.Visit(expression);
        expression.ResultType = expression.Function.ResultType;
    }
}