using Ast.Expressions;

namespace Ast.Statements;

/// <summary>
///  Ветвление: выполняет блок, если условие истинно, иначе ветку else, если она есть.
/// </summary>
public sealed class IfStatement : Statement
{
    public IfStatement(Expression condition, BlockStatement thenBranch, Statement? elseBranch)
    {
        Condition = condition;
        ThenBranch = thenBranch;
        ElseBranch = elseBranch;
    }

    public Expression Condition { get; }

    public BlockStatement ThenBranch { get; }

    /// <summary>
    ///  Ветка else: блок либо следующее ветвление; <c>null</c>, если ветки нет.
    /// </summary>
    public Statement? ElseBranch { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}