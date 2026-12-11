using System.Runtime.CompilerServices;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Execution;

/// <summary>
///  Выполняет программу по её AST.
///  Программа должна пройти проверку семантики: выполнение опирается на вычисленные атрибуты узлов AST
///  и не повторяет проверки правил семантики.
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
    ///  Текущая область видимости переменных.
    /// </summary>
    private VariableScope scope = new(parent: null);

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
        // Объявления функций не выполняются: вызов находит функцию по атрибуту, вычисленному при проверке семантики.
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
        expression.Value.Accept(this);
        scope.Assign(expression.VariableName, values.Peek());
    }

    public void Visit(UnaryMinusExpression expression)
    {
        expression.Operand.Accept(this);
        values.Push(Arithmetic.Negate(values.Pop()));
    }

    public void Visit(BinaryOperationExpression expression)
    {
        // Левый операнд вычисляется раньше правого, поэтому правый оказывается на вершине стека.
        expression.Left.Accept(this);
        expression.Right.Accept(this);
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
            argument.Accept(this);
        }

        switch (expression.Function)
        {
            case FunctionDeclaration function:
                CallFunction(function);
                break;
            case BuiltinFunction builtin:
                CallBuiltin(builtin.Name, expression.Arguments.Count);
                break;
            default:
                throw new InvalidOperationException($"Неизвестный вид функции {expression.Function.GetType()}");
        }
    }

    public void Visit(ExpressionStatement statement)
    {
        statement.Expression.Accept(this);

        // Значение выражения, если оно есть, отбрасывается.
        if (statement.Expression.ResultType is not null)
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
        // Возвращаемое значение остаётся на стеке до завершения вызова функции.
        statement.Value?.Accept(this);
        isReturning = true;
    }

    public void Visit(VariableDeclaration declaration)
    {
        // Начальное значение вычисляется до объявления, поэтому не видит объявляемую переменную.
        declaration.InitialValue.Accept(this);
        scope.Define(declaration.Name, values.Pop());
    }

    public void Visit(ParameterDeclaration declaration)
    {
        // Значение аргумента берётся с вершины стека.
        scope.Define(declaration.Name, values.Pop());
    }

    public void Visit(FunctionDeclaration declaration)
    {
        // Объявление функции ничего не выполняет: тело выполняется при вызове.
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
    private void CallFunction(FunctionDeclaration function)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new RuntimeException("переполнение стека вызовов");
        }

        VariableScope callerScope = scope;
        scope = new VariableScope(parent: null);
        try
        {
            // Последний аргумент лежит на вершине стека, поэтому параметры получают значения в обратном порядке.
            for (int i = function.Parameters.Count - 1; i >= 0; i--)
            {
                function.Parameters[i].Accept(this);
            }

            // Параметры и переменные тела функции находятся в одной области видимости.
            // Функция с типом результата всегда завершается инструкцией return, которая оставляет значение на стеке.
            ExecuteStatements(function.Body.Statements);
            isReturning = false;
        }
        finally
        {
            scope = callerScope;
        }
    }
}