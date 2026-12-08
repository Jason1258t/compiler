using Ast.Declarations;
using Ast.Statements;

namespace Ast;

/// <summary>
///  Корень AST: объявления функций и инструкции верхнего уровня в порядке их записи.
/// </summary>
public sealed class ProgramNode : AstNode
{
    public ProgramNode(IReadOnlyList<FunctionDeclaration> functions, IReadOnlyList<Statement> statements)
    {
        Functions = functions;
        Statements = statements;
    }

    public IReadOnlyList<FunctionDeclaration> Functions { get; }

    public IReadOnlyList<Statement> Statements { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}