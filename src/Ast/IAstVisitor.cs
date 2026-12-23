using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Ast;

/// <summary>
///  Посетитель узлов AST: содержит по одному методу для каждого конкретного типа узла.
/// </summary>
public interface IAstVisitor
{
    void Visit(ProgramNode program);

    void Visit(LiteralExpression expression);

    void Visit(ArrayExpression expression);

    void Visit(IndexExpression expression);

    void Visit(VariableAccessExpression expression);

    void Visit(AssignmentExpression expression);

    void Visit(ElementAssignmentExpression expression);

    void Visit(UnaryOperationExpression expression);

    void Visit(BinaryOperationExpression expression);

    void Visit(FunctionCallExpression expression);

    void Visit(ExpressionStatement statement);

    void Visit(DeclarationStatement statement);

    void Visit(BlockStatement statement);

    void Visit(ReturnStatement statement);

    void Visit(IfStatement statement);

    void Visit(WhileStatement statement);

    void Visit(ForStatement statement);

    void Visit(BreakStatement statement);

    void Visit(ContinueStatement statement);

    void Visit(VariableDeclaration declaration);

    void Visit(ParameterDeclaration declaration);

    void Visit(FunctionDeclaration declaration);
}