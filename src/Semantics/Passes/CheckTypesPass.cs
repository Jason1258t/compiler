using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Semantics.Passes;

/// <summary>
///  Проверяет, что тип значения совпадает с типом места, куда оно записывается:
///  переменной при инициализации и присваивании, параметра при вызове функции, результата функции в <c>return</c>.
///  Проверяет, что условия ветвлений и циклов имеют тип <c>bool</c>.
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

        // Аргументы встроенных функций проверяются при выборе варианта функции.
        if (expression.Function is FunctionDeclaration function)
        {
            for (int i = 0; i < expression.Arguments.Count; i++)
            {
                TypeRules.Expect(expression.Arguments[i], function.Parameters[i].Type);
            }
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

    public override void Visit(IfStatement statement)
    {
        base.Visit(statement);
        TypeRules.Expect(statement.Condition, DataType.Bool);
    }

    public override void Visit(WhileStatement statement)
    {
        base.Visit(statement);
        TypeRules.Expect(statement.Condition, DataType.Bool);
    }

    public override void Visit(ForStatement statement)
    {
        base.Visit(statement);
        TypeRules.Expect(statement.Condition, DataType.Bool);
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