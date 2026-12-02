using Ast.Expressions;

namespace Ast.Statements;

/// <summary>
///  Инструкция возврата из функции: с возвращаемым значением либо без него.
/// </summary>
public sealed class ReturnStatement : Statement
{
    public ReturnStatement(Expression? value)
    {
        Value = value;
    }

    /// <summary>
    ///  Возвращаемое значение; <c>null</c>, если функция не возвращает значения.
    /// </summary>
    public Expression? Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}