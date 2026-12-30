using System.Runtime.CompilerServices;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Semantics.Passes;

/// <summary>
///  Базовый класс проходов проверки семантики.
///  По умолчанию обходит все дочерние узлы в порядке их выполнения, ничего не проверяя.
///  Конкретный проход переопределяет методы нужных узлов: вычисляет атрибуты и проверяет правила.
/// </summary>
public abstract class AbstractPass : IAstVisitor
{
    /// <summary>
    ///  Функция, объявление которой обходится, либо <c>null</c> для инструкций верхнего уровня.
    /// </summary>
    protected FunctionDeclaration? CurrentFunction { get; private set; }

    public virtual void Visit(ProgramNode program)
    {
        foreach (FunctionDeclaration function in program.Functions)
        {
            VisitNode(function);
        }

        VisitAll(program.Statements);
    }

    public virtual void Visit(LiteralExpression expression)
    {
    }

    public virtual void Visit(ArrayExpression expression)
    {
        VisitAll(expression.Elements);
    }

    public virtual void Visit(IndexExpression expression)
    {
        VisitNode(expression.Target);
        VisitNode(expression.Index);
    }

    public virtual void Visit(VariableAccessExpression expression)
    {
    }

    public virtual void Visit(AssignmentExpression expression)
    {
        VisitNode(expression.Value);
    }

    public virtual void Visit(ElementAssignmentExpression expression)
    {
        VisitNode(expression.Element);
        VisitNode(expression.Value);
    }

    public virtual void Visit(UnaryOperationExpression expression)
    {
        VisitNode(expression.Operand);
    }

    public virtual void Visit(BinaryOperationExpression expression)
    {
        VisitNode(expression.Left);
        VisitNode(expression.Right);
    }

    public virtual void Visit(FunctionCallExpression expression)
    {
        VisitAll(expression.Arguments);
    }

    public virtual void Visit(ExpressionStatement statement)
    {
        VisitNode(statement.Expression);
    }

    public virtual void Visit(DeclarationStatement statement)
    {
        VisitNode(statement.Declaration);
    }

    public virtual void Visit(BlockStatement statement)
    {
        VisitAll(statement.Statements);
    }

    public virtual void Visit(ReturnStatement statement)
    {
        VisitNode(statement.Value);
    }

    public virtual void Visit(IfStatement statement)
    {
        VisitNode(statement.Condition);
        VisitNode(statement.ThenBranch);
        VisitNode(statement.ElseBranch);
    }

    public virtual void Visit(WhileStatement statement)
    {
        VisitNode(statement.Condition);
        VisitLoopBody(statement.Body);
    }

    public virtual void Visit(ForStatement statement)
    {
        VisitNode(statement.Initializer);
        VisitNode(statement.Condition);
        VisitNode(statement.Step);
        VisitLoopBody(statement.Body);
    }

    public virtual void Visit(BreakStatement statement)
    {
    }

    public virtual void Visit(ContinueStatement statement)
    {
    }

    public virtual void Visit(VariableDeclaration declaration)
    {
        VisitNode(declaration.InitialValue);
    }

    public virtual void Visit(ParameterDeclaration declaration)
    {
    }

    public virtual void Visit(FunctionDeclaration declaration)
    {
        CurrentFunction = declaration;
        try
        {
            VisitAll(declaration.Parameters);
            VisitFunctionBody(declaration.Body);
        }
        finally
        {
            CurrentFunction = null;
        }
    }

    /// <summary>
    ///  Обходит тело цикла <c>while</c> или <c>for</c>.
    ///  Проход переопределяет метод, чтобы учитывать, что узлы находятся внутри цикла.
    /// </summary>
    protected virtual void VisitLoopBody(BlockStatement body)
    {
        VisitNode(body);
    }

    /// <summary>
    ///  Обходит тело функции после её параметров.
    ///  Проход переопределяет метод, если тело функции обрабатывается иначе, чем вложенный блок.
    /// </summary>
    protected virtual void VisitFunctionBody(BlockStatement body)
    {
        VisitNode(body);
    }

    /// <summary>
    ///  Обходит узлы по порядку.
    /// </summary>
    protected void VisitAll(IEnumerable<AstNode> nodes)
    {
        foreach (AstNode node in nodes)
        {
            VisitNode(node);
        }
    }

    /// <summary>
    ///  Обходит дочерний узел, если он есть.
    ///  Все проходы обходят узлы через этот метод, поэтому глубина обхода проверяется в одном месте.
    /// </summary>
    /// <exception cref="SemanticException">Если стека не хватает для обхода вложенных узлов.</exception>
    private void VisitNode(AstNode? node)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new SemanticException(SemanticErrors.NestingTooDeep());
        }

        node?.Accept(this);
    }
}