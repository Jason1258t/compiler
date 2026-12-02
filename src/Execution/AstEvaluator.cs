using System.Runtime.CompilerServices;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Execution;

/// <summary>
///  Выполняет программу по её AST.
///  Выражения вычисляются стековым методом: узел выражения кладёт своё значение на вершину стека значений,
///  а операция снимает со стека значения своих операндов.
///  Вызов функции без результата не кладёт значение на стек.
/// </summary>
public class AstEvaluator : IAstVisitor
{
    private readonly Builtins builtins;

    /// <summary>
    ///  Стек значений: операнды вычисляемых операций, аргументы вызываемых функций и возвращаемые значения.
    /// </summary>
    private readonly Stack<int> values = [];

    /// <summary>
    ///  Пользовательские функции программы, доступные по имени.
    /// </summary>
    private readonly Dictionary<string, FunctionDeclaration> functions = [];

    /// <summary>
    ///  Текущая область видимости переменных.
    /// </summary>
    private VariableScope scope = new(parent: null);

    /// <summary>
    ///  Выполняемая функция либо <c>null</c>, если выполняются инструкции верхнего уровня.
    /// </summary>
    private FunctionDeclaration? currentFunction;

    /// <summary>
    ///  Истина после выполнения <c>return</c>, пока не завершится выполняемая функция.
    /// </summary>
    private bool isReturning;

    /// <param name="builtins">Встроенные функции, которым делегируются ввод и вывод.</param>
    public AstEvaluator(Builtins builtins)
    {
        this.builtins = builtins;
    }

    /// <summary>
    ///  Выполняет программу.
    /// </summary>
    /// <exception cref="RuntimeException">При ошибке выполнения.</exception>
    public void Execute(ProgramNode program)
    {
        program.Accept(this);
    }

    public void Visit(ProgramNode program)
    {
        // Функции регистрируются до выполнения инструкций, поэтому их можно вызывать до места объявления.
        foreach (FunctionDeclaration function in program.Functions)
        {
            function.Accept(this);
        }

        ExecuteStatements(program.Statements);
    }

    public void Visit(LiteralExpression expression)
    {
        values.Push(expression.Value);
    }

    public void Visit(VariableAccessExpression expression)
    {
        values.Push(scope.Get(expression.Name));
    }

    public void Visit(AssignmentExpression expression)
    {
        // Присвоенное значение остаётся на стеке как значение выражения присваивания.
        EvaluateValue(expression.Value);
        scope.Assign(expression.VariableName, values.Peek());
    }

    public void Visit(UnaryMinusExpression expression)
    {
        EvaluateValue(expression.Operand);
        values.Push(Arithmetic.Negate(values.Pop()));
    }

    public void Visit(BinaryOperationExpression expression)
    {
        // Левый операнд вычисляется раньше правого, поэтому правый оказывается на вершине стека.
        EvaluateValue(expression.Left);
        EvaluateValue(expression.Right);
        int right = values.Pop();
        int left = values.Pop();

        values.Push(expression.Operation switch
        {
            BinaryOperation.Add => Arithmetic.Add(left, right),
            BinaryOperation.Subtract => Arithmetic.Subtract(left, right),
            BinaryOperation.Multiply => Arithmetic.Multiply(left, right),
            BinaryOperation.Divide => Arithmetic.Divide(left, right),
            BinaryOperation.Modulo => Arithmetic.Modulo(left, right),
            _ => throw new InvalidOperationException($"Неизвестная бинарная операция {expression.Operation}"),
        });
    }

    public void Visit(FunctionCallExpression expression)
    {
        // Аргументы вычисляются слева направо, поэтому последний аргумент оказывается на вершине стека.
        foreach (Expression argument in expression.Arguments)
        {
            EvaluateValue(argument);
        }

        if (functions.TryGetValue(expression.Name, out FunctionDeclaration? function))
        {
            CallFunction(function, expression.Arguments.Count);
        }
        else
        {
            CallBuiltin(expression.Name, expression.Arguments.Count);
        }
    }

    public void Visit(ExpressionStatement statement)
    {
        int depth = values.Count;
        statement.Expression.Accept(this);

        // Значение выражения, если оно есть, отбрасывается.
        if (values.Count > depth)
        {
            values.Pop();
        }
    }

    public void Visit(DeclarationStatement statement)
    {
        statement.Declaration.Accept(this);
    }

    public void Visit(BlockStatement statement)
    {
        VariableScope outerScope = scope;
        scope = new VariableScope(outerScope);
        try
        {
            ExecuteStatements(statement.Statements);
        }
        finally
        {
            scope = outerScope;
        }
    }

    public void Visit(ReturnStatement statement)
    {
        FunctionDeclaration function = currentFunction
            ?? throw new InvalidOperationException("Инструкция return выполняется вне функции");

        // Возвращаемое значение остаётся на стеке до завершения вызова функции.
        if (statement.Value is not null)
        {
            if (function.ResultType is null)
            {
                throw new RuntimeException($"функция '{function.Name}' не должна возвращать значение");
            }

            EvaluateValue(statement.Value);
        }

        isReturning = true;
    }

    public void Visit(VariableDeclaration declaration)
    {
        // Начальное значение вычисляется до объявления, поэтому не видит объявляемую переменную.
        EvaluateValue(declaration.InitialValue);
        scope.Define(declaration.Name, values.Pop());
    }

    public void Visit(ParameterDeclaration declaration)
    {
        // Значение аргумента берётся с вершины стека.
        scope.Define(declaration.Name, values.Pop());
    }

    public void Visit(FunctionDeclaration declaration)
    {
        if (builtins.Contains(declaration.Name) || !functions.TryAdd(declaration.Name, declaration))
        {
            throw new RuntimeException($"функция '{declaration.Name}' уже объявлена");
        }

        HashSet<string> parameterNames = [];
        foreach (ParameterDeclaration parameter in declaration.Parameters)
        {
            if (!parameterNames.Add(parameter.Name))
            {
                throw new RuntimeException($"параметр '{parameter.Name}' функции '{declaration.Name}' уже объявлен");
            }
        }
    }

    /// <summary>
    ///  Вычисляет выражение и проверяет, что оно положило значение на стек.
    /// </summary>
    private void EvaluateValue(Expression expression)
    {
        int depth = values.Count;
        expression.Accept(this);
        if (values.Count == depth)
        {
            throw new RuntimeException("выражение не возвращает значения");
        }
    }

    /// <summary>
    ///  Выполняет инструкции по порядку, пока не встретится <c>return</c>.
    /// </summary>
    private void ExecuteStatements(IReadOnlyList<Statement> statements)
    {
        foreach (Statement statement in statements)
        {
            statement.Accept(this);
            if (isReturning)
            {
                return;
            }
        }
    }

    /// <summary>
    ///  Вызывает встроенную функцию, снимая со стека значения аргументов.
    /// </summary>
    private void CallBuiltin(string name, int argumentCount)
    {
        int[] arguments = new int[argumentCount];
        for (int i = argumentCount - 1; i >= 0; i--)
        {
            arguments[i] = values.Pop();
        }

        if (builtins.Call(name, arguments) is int result)
        {
            values.Push(result);
        }
    }

    /// <summary>
    ///  Вызывает пользовательскую функцию, значения аргументов которой лежат на стеке.
    ///  Тело функции выполняется в новой области видимости, которая не видит переменные вызывающего кода.
    /// </summary>
    private void CallFunction(FunctionDeclaration function, int argumentCount)
    {
        if (argumentCount != function.Parameters.Count)
        {
            throw new RuntimeException(
                $"функция '{function.Name}' ожидает аргументов: {function.Parameters.Count}, передано: {argumentCount}"
            );
        }

        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new RuntimeException("переполнение стека вызовов");
        }

        VariableScope callerScope = scope;
        FunctionDeclaration? callerFunction = currentFunction;
        scope = new VariableScope(parent: null);
        currentFunction = function;
        try
        {
            // Последний аргумент лежит на вершине стека, поэтому параметры получают значения в обратном порядке.
            for (int i = function.Parameters.Count - 1; i >= 0; i--)
            {
                function.Parameters[i].Accept(this);
            }

            // Параметры и переменные тела функции находятся в одной области видимости.
            int depth = values.Count;
            ExecuteStatements(function.Body.Statements);
            isReturning = false;

            if (function.ResultType is not null && values.Count == depth)
            {
                throw new RuntimeException($"функция '{function.Name}' завершилась без возврата значения");
            }
        }
        finally
        {
            scope = callerScope;
            currentFunction = callerFunction;
        }
    }
}