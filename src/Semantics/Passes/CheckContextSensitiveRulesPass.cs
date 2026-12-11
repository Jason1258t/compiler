using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Semantics.Passes;

/// <summary>
///  Проверяет правила, которые зависят от контекста конструкции, но не от типов выражений:
///  число аргументов вызова, форму инструкции <c>return</c>, завершение функции инструкцией <c>return</c>
///  и расположение инструкций <c>break</c> и <c>continue</c> внутри цикла.
///  Вычисляет атрибут <see cref="Statement.AlwaysReturns"/>.
/// </summary>
public sealed class CheckContextSensitiveRulesPass : AbstractPass
{
    /// <summary>
    ///  Функция, тело которой обходится, либо <c>null</c> для инструкций верхнего уровня.
    /// </summary>
    private FunctionDeclaration? currentFunction;

    /// <summary>
    ///  Число циклов, в теле которых находится обходимый узел.
    /// </summary>
    private int loopDepth;

    public override void Visit(FunctionCallExpression expression)
    {
        base.Visit(expression);

        int actual = expression.Arguments.Count;
        (int expected, bool isVariadic) = expression.Function switch
        {
            FunctionDeclaration function => (function.Parameters.Count, false),
            BuiltinFunction builtin => (builtin.ParameterCount, builtin.IsVariadic),
            _ => throw new InvalidOperationException($"Неизвестный вид функции {expression.Function.GetType()}"),
        };

        if (isVariadic && actual < expected)
        {
            throw new SemanticException(SemanticErrors.TooFewArguments(expression.Name, expected, actual));
        }

        if (!isVariadic && actual != expected)
        {
            throw new SemanticException(SemanticErrors.ArgumentCountMismatch(expression.Name, expected, actual));
        }
    }

    public override void Visit(ExpressionStatement statement)
    {
        base.Visit(statement);
        statement.AlwaysReturns = false;
    }

    public override void Visit(DeclarationStatement statement)
    {
        base.Visit(statement);
        statement.AlwaysReturns = false;
    }

    public override void Visit(BlockStatement statement)
    {
        base.Visit(statement);
        statement.AlwaysReturns = statement.Statements.Any(nested => nested.AlwaysReturns);
    }

    public override void Visit(IfStatement statement)
    {
        base.Visit(statement);
        statement.AlwaysReturns = statement.ThenBranch.AlwaysReturns && statement.ElseBranch is { AlwaysReturns: true };
    }

    public override void Visit(WhileStatement statement)
    {
        statement.Condition.Accept(this);
        VisitLoopBody(statement.Body);

        // Тело цикла может не выполниться ни разу, поэтому цикл не завершает функцию.
        statement.AlwaysReturns = false;
    }

    public override void Visit(ForStatement statement)
    {
        statement.Initializer?.Accept(this);
        statement.Condition.Accept(this);
        statement.Step?.Accept(this);
        VisitLoopBody(statement.Body);
        statement.AlwaysReturns = false;
    }

    public override void Visit(BreakStatement statement)
    {
        base.Visit(statement);
        CheckInsideLoop("break");
        statement.AlwaysReturns = false;
    }

    public override void Visit(ContinueStatement statement)
    {
        base.Visit(statement);
        CheckInsideLoop("continue");
        statement.AlwaysReturns = false;
    }

    public override void Visit(ReturnStatement statement)
    {
        base.Visit(statement);

        // Синтаксический анализатор допускает return только в теле функции.
        FunctionDeclaration function = currentFunction
            ?? throw new InvalidOperationException("Инструкция return находится вне функции");

        if (function.ResultType is { } resultType && statement.Value is null)
        {
            throw new SemanticException(SemanticErrors.MissingReturnValue(function.Name, resultType));
        }

        if (function.ResultType is null && statement.Value is not null)
        {
            throw new SemanticException(SemanticErrors.UnexpectedReturnValue(function.Name));
        }

        statement.AlwaysReturns = true;
    }

    public override void Visit(FunctionDeclaration declaration)
    {
        currentFunction = declaration;
        try
        {
            base.Visit(declaration);
        }
        finally
        {
            currentFunction = null;
        }

        if (declaration.ResultType is not null && !declaration.Body.AlwaysReturns)
        {
            throw new SemanticException(SemanticErrors.MissingReturn(declaration.Name));
        }
    }

    private void VisitLoopBody(BlockStatement body)
    {
        loopDepth++;
        try
        {
            body.Accept(this);
        }
        finally
        {
            loopDepth--;
        }
    }

    private void CheckInsideLoop(string statementName)
    {
        if (loopDepth == 0)
        {
            throw new SemanticException(SemanticErrors.OutsideLoop(statementName));
        }
    }
}