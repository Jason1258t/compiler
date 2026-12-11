using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Semantics.Passes;

/// <summary>
///  Проверяет правила, которые зависят от контекста конструкции, но не от типов выражений:
///  число аргументов вызова, форму инструкции <c>return</c> и завершение функции инструкцией <c>return</c>.
///  Вычисляет атрибут <see cref="Statement.AlwaysReturns"/>.
/// </summary>
public sealed class CheckContextSensitiveRulesPass : AbstractPass
{
    /// <summary>
    ///  Функция, тело которой обходится, либо <c>null</c> для инструкций верхнего уровня.
    /// </summary>
    private FunctionDeclaration? currentFunction;

    public override void Visit(FunctionCallExpression expression)
    {
        base.Visit(expression);

        AbstractFunctionDeclaration function = expression.Function;
        int expected = function.Parameters.Count;
        int actual = expression.Arguments.Count;
        if (function is BuiltinFunction { IsVariadic: true })
        {
            if (actual < expected)
            {
                throw new SemanticException(SemanticErrors.TooFewArguments(function.Name, expected, actual));
            }
        }
        else if (actual != expected)
        {
            throw new SemanticException(SemanticErrors.ArgumentCountMismatch(function.Name, expected, actual));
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
}