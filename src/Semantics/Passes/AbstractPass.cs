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
            function.Accept(this);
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
        expression.Target.Accept(this);
        expression.Index.Accept(this);
    }

    public virtual void Visit(VariableAccessExpression expression)
    {
    }

    public virtual void Visit(AssignmentExpression expression)
    {
        expression.Value.Accept(this);
    }

    public virtual void Visit(ElementAssignmentExpression expression)
    {
        expression.Element.Accept(this);
        expression.Value.Accept(this);
    }

    public virtual void Visit(UnaryOperationExpression expression)
    {
        expression.Operand.Accept(this);
    }

    public virtual void Visit(BinaryOperationExpression expression)
    {
        expression.Left.Accept(this);
        expression.Right.Accept(this);
    }

    public virtual void Visit(FunctionCallExpression expression)
    {
        VisitAll(expression.Arguments);
    }

    public virtual void Visit(ExpressionStatement statement)
    {
        statement.Expression.Accept(this);
    }

    public virtual void Visit(DeclarationStatement statement)
    {
        statement.Declaration.Accept(this);
    }

    public virtual void Visit(BlockStatement statement)
    {
        VisitAll(statement.Statements);
    }

    public virtual void Visit(ReturnStatement statement)
    {
        statement.Value?.Accept(this);
    }

    public virtual void Visit(IfStatement statement)
    {
        statement.Condition.Accept(this);
        statement.ThenBranch.Accept(this);
        statement.ElseBranch?.Accept(this);
    }

    public virtual void Visit(WhileStatement statement)
    {
        statement.Condition.Accept(this);
        VisitLoopBody(statement.Body);
    }

    public virtual void Visit(ForStatement statement)
    {
        statement.Initializer?.Accept(this);
        statement.Condition.Accept(this);
        statement.Step?.Accept(this);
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
        declaration.InitialValue.Accept(this);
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
        body.Accept(this);
    }

    /// <summary>
    ///  Обходит тело функции после её параметров.
    ///  Проход переопределяет метод, если тело функции обрабатывается иначе, чем вложенный блок.
    /// </summary>
    protected virtual void VisitFunctionBody(BlockStatement body)
    {
        body.Accept(this);
    }

    /// <summary>
    ///  Обходит узлы по порядку.
    /// </summary>
    protected void VisitAll(IEnumerable<AstNode> nodes)
    {
        foreach (AstNode node in nodes)
        {
            node.Accept(this);
        }
    }
}