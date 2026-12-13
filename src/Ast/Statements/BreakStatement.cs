namespace Ast.Statements;

/// <summary>
///  Инструкция break: завершает ближайший цикл.
/// </summary>
public sealed class BreakStatement : Statement
{
    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}