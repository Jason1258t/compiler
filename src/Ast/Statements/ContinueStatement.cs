namespace Ast.Statements;

/// <summary>
///  Инструкция continue: завершает текущую итерацию ближайшего цикла.
/// </summary>
public sealed class ContinueStatement : Statement
{
    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}