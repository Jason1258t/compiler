using Ast.Expressions;

namespace Ast.Statements;

/// <summary>
///  Цикл for: однократная инициализация, условие перед каждой итерацией и шаг после каждой итерации.
///  Образует область видимости, в которой объявляется переменная из инициализации.
/// </summary>
public sealed class ForStatement : Statement
{
    public ForStatement(Statement? initializer, Expression condition, Expression? step, BlockStatement body)
    {
        Initializer = initializer;
        Condition = condition;
        Step = step;
        Body = body;
    }

    /// <summary>
    ///  Инициализация: объявление переменной либо выражение-инструкция; <c>null</c>, если её нет.
    /// </summary>
    public Statement? Initializer { get; }

    public Expression Condition { get; }

    /// <summary>
    ///  Шаг цикла; <c>null</c>, если его нет.
    /// </summary>
    public Expression? Step { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}