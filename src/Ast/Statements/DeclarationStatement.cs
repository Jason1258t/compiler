using Ast.Declarations;

namespace Ast.Statements;

/// <summary>
///  Инструкция, которая добавляет объявление в текущую область видимости.
/// </summary>
public sealed class DeclarationStatement : Statement
{
    public DeclarationStatement(Declaration declaration)
    {
        Declaration = declaration;
    }

    public Declaration Declaration { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}