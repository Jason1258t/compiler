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

    void Visit(VariableAccessExpression expression);

    void Visit(AssignmentExpression expression);

    void Visit(UnaryMinusExpression expression);

    void Visit(BinaryOperationExpression expression);

    void Visit(FunctionCallExpression expression);

    void Visit(ExpressionStatement statement);

    void Visit(DeclarationStatement statement);

    void Visit(BlockStatement statement);

    void Visit(ReturnStatement statement);

    void Visit(VariableDeclaration declaration);

    void Visit(ParameterDeclaration declaration);

    void Visit(FunctionDeclaration declaration);
}