using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Semantics.Passes;

/// <summary>
///  Проверяет, что тип значения совпадает с типом места, куда оно записывается:
///  переменной при инициализации и присваивании, параметра при вызове функции, результата функции в <c>return</c>.
/// </summary>
public sealed class CheckTypesPass : AbstractPass
{
    /// <summary>
    ///  Функция, тело которой обходится, либо <c>null</c> для инструкций верхнего уровня.
    /// </summary>
    private FunctionDeclaration? currentFunction;

    public override void Visit(AssignmentExpression expression)
    {
        base.Visit(expression);
        TypeRules.Expect(expression.Value, expression.Variable.Type);
    }

    public override void Visit(FunctionCallExpression expression)
    {
        base.Visit(expression);

        // Лишние аргументы функции с переменным числом аргументов имеют тип последнего параметра.
        IReadOnlyList<ParameterDeclaration> parameters = expression.Function.Parameters;
        for (int i = 0; i < expression.Arguments.Count; i++)
        {
            ParameterDeclaration parameter = parameters[Math.Min(i, parameters.Count - 1)];
            TypeRules.Expect(expression.Arguments[i], parameter.Type);
        }
    }

    public override void Visit(ReturnStatement statement)
    {
        base.Visit(statement);

        // Форма инструкции return уже проверена: выражение есть только в функции с типом результата.
        if (statement.Value is not null && currentFunction?.ResultType is { } resultType)
        {
            TypeRules.Expect(statement.Value, resultType);
        }
    }

    public override void Visit(VariableDeclaration declaration)
    {
        base.Visit(declaration);
        TypeRules.Expect(declaration.InitialValue, declaration.Type);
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
    }
}