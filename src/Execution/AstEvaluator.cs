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
    private readonly Stack<Value> values = [];

    /// <summary>
    ///  Текущая область видимости переменных.
    /// </summary>
    private VariableScope scope = new(parent: null);

    /// <summary>
    ///  Истина после выполнения <c>return</c>, пока не завершится выполняемая функция.
    /// </summary>
    private bool isReturning;

    /// <summary>
    ///  Инструкция break или continue, которая прерывает выполнение тела ближайшего цикла.
    /// </summary>
    private LoopJump loopJump;

    /// <summary>
    ///  Создаёт интерпретатор дерева с указанными встроенными функциями.
    /// </summary>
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
        values.Push(expression.Value switch
        {
            int number => Value.FromInt(number),
            double number => Value.FromFloat(number),
            bool flag => Value.FromBool(flag),
            string text => Value.FromString(text),
            _ => throw new InvalidOperationException($"Неизвестный тип литерала {expression.Type}"),
        });
    }

    public void Visit(ArrayExpression expression)
    {
        Value[] items = new Value[expression.Elements.Count];
        for (int i = 0; i < items.Length; i++)
        {
            VisitNode(expression.Elements[i]);
            items[i] = values.Pop();
        }

        values.Push(Value.FromArray(expression.ResultType!.Value, items));
    }

    public void Visit(IndexExpression expression)
    {
        VisitNode(expression.Target);
        VisitNode(expression.Index);
        int index = values.Pop().AsInt();
        Value[] items = values.Pop().AsArray();

        values.Push(ArrayOperations.GetElement(items, index));
    }

    public void Visit(VariableAccessExpression expression)
    {
        values.Push(scope.Get(expression.Name));
    }

    public void Visit(AssignmentExpression expression)
    {
        // Присвоенное значение остаётся на стеке как значение выражения присваивания.
        VisitNode(expression.Value);
        scope.Assign(expression.VariableName, values.Peek());
    }

    public void Visit(ElementAssignmentExpression expression)
    {
        // Массив, индекс и значение вычисляются слева направо, поэтому значение оказывается на вершине стека.
        VisitNode(expression.Element.Target);
        VisitNode(expression.Element.Index);
        VisitNode(expression.Value);
        Value value = values.Pop();
        int index = values.Pop().AsInt();
        Value[] items = values.Pop().AsArray();

        ArrayOperations.SetElement(items, index, value);
        values.Push(value);
    }

    public void Visit(UnaryOperationExpression expression)
    {
        VisitNode(expression.Operand);
        Value operand = values.Pop();

        values.Push(expression.Operation switch
        {
            UnaryOperation.Minus when operand.Type == DataType.Float => Value.FromFloat(-operand.AsFloat()),
            UnaryOperation.Minus => Value.FromInt(Arithmetic.Negate(operand.AsInt())),
            UnaryOperation.LogicalNot => Value.FromBool(!operand.AsBool()),
            _ => throw new InvalidOperationException($"Неизвестная унарная операция {expression.Operation}"),
        });
    }

    public void Visit(BinaryOperationExpression expression)
    {
        if (expression.Operation is BinaryOperation.LogicalAnd or BinaryOperation.LogicalOr)
        {
            EvaluateShortCircuit(expression);
            return;
        }

        // Левый операнд вычисляется раньше правого, поэтому правый оказывается на вершине стека.
        VisitNode(expression.Left);
        VisitNode(expression.Right);
        Value right = values.Pop();
        Value left = values.Pop();

        values.Push(expression.Operation switch
        {
            BinaryOperation.Equal => Value.FromBool(left == right),
            BinaryOperation.NotEqual => Value.FromBool(left != right),
            BinaryOperation.Add when left.Type == DataType.Str => Value.FromString(StringOperations.Concat(left.AsString(), right.AsString())),
            BinaryOperation.Add when ArrayTypes.ElementType(left.Type) is not null =>
                Value.FromArray(left.Type, ArrayOperations.Concat(left.AsArray(), right.AsArray())),
            _ when left.Type == DataType.Float => EvaluateFloatOperation(expression.Operation, left.AsFloat(), right.AsFloat()),
            _ => EvaluateIntegerOperation(expression.Operation, left.AsInt(), right.AsInt()),
        });
    }

    public void Visit(FunctionCallExpression expression)
    {
        // Аргументы вычисляются слева направо, поэтому последний аргумент оказывается на вершине стека.
        foreach (Expression argument in expression.Arguments)
        {
            VisitNode(argument);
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
        EvaluateAndDiscard(statement.Expression);
    }

    public void Visit(DeclarationStatement statement)
    {
        VisitNode(statement.Declaration);
    }

    public void Visit(BlockStatement statement)
    {
        ExecuteInNestedScope(() => ExecuteStatements(statement.Statements));
    }

    public void Visit(IfStatement statement)
    {
        if (EvaluateCondition(statement.Condition))
        {
            VisitNode(statement.ThenBranch);
        }
        else
        {
            VisitNode(statement.ElseBranch);
        }
    }

    public void Visit(WhileStatement statement)
    {
        while (EvaluateCondition(statement.Condition) && ExecuteLoopBody(statement.Body))
        {
        }
    }

    public void Visit(ForStatement statement)
    {
        // Переменная из инициализации объявляется в области видимости цикла.
        ExecuteInNestedScope(() =>
        {
            VisitNode(statement.Initializer);
            while (EvaluateCondition(statement.Condition) && ExecuteLoopBody(statement.Body))
            {
                if (statement.Step is not null)
                {
                    EvaluateAndDiscard(statement.Step);
                }
            }
        });
    }

    public void Visit(BreakStatement statement)
    {
        loopJump = LoopJump.Break;
    }

    public void Visit(ContinueStatement statement)
    {
        loopJump = LoopJump.Continue;
    }

    public void Visit(ReturnStatement statement)
    {
        // Возвращаемое значение остаётся на стеке до завершения вызова функции.
        VisitNode(statement.Value);
        isReturning = true;
    }

    public void Visit(VariableDeclaration declaration)
    {
        // Начальное значение вычисляется до объявления, поэтому не видит объявляемую переменную.
        VisitNode(declaration.InitialValue);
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
    ///  Вычисляет операцию над целыми числами: арифметическую операцию или сравнение.
    /// </summary>
    private static Value EvaluateIntegerOperation(BinaryOperation operation, int left, int right)
    {
        return operation switch
        {
            BinaryOperation.Add => Value.FromInt(Arithmetic.Add(left, right)),
            BinaryOperation.Subtract => Value.FromInt(Arithmetic.Subtract(left, right)),
            BinaryOperation.Multiply => Value.FromInt(Arithmetic.Multiply(left, right)),
            BinaryOperation.Divide => Value.FromInt(Arithmetic.Divide(left, right)),
            BinaryOperation.Modulo => Value.FromInt(Arithmetic.Modulo(left, right)),
            BinaryOperation.Less => Value.FromBool(left < right),
            BinaryOperation.LessOrEqual => Value.FromBool(left <= right),
            BinaryOperation.Greater => Value.FromBool(left > right),
            BinaryOperation.GreaterOrEqual => Value.FromBool(left >= right),
            _ => throw new InvalidOperationException($"Неизвестная бинарная операция {operation}"),
        };
    }

    /// <summary>
    ///  Вычисляет операцию над числами с плавающей точкой: арифметическую операцию или сравнение.
    /// </summary>
    private static Value EvaluateFloatOperation(BinaryOperation operation, double left, double right)
    {
        return operation switch
        {
            BinaryOperation.Add => Value.FromFloat(FloatArithmetic.Add(left, right)),
            BinaryOperation.Subtract => Value.FromFloat(FloatArithmetic.Subtract(left, right)),
            BinaryOperation.Multiply => Value.FromFloat(FloatArithmetic.Multiply(left, right)),
            BinaryOperation.Divide => Value.FromFloat(FloatArithmetic.Divide(left, right)),
            BinaryOperation.Less => Value.FromBool(left < right),
            BinaryOperation.LessOrEqual => Value.FromBool(left <= right),
            BinaryOperation.Greater => Value.FromBool(left > right),
            BinaryOperation.GreaterOrEqual => Value.FromBool(left >= right),
            _ => throw new InvalidOperationException($"Операция {operation} не применима к числам с плавающей точкой"),
        };
    }

    /// <summary>
    ///  Вычисляет логическую операцию по короткой схеме:
    ///  правый операнд вычисляется, только если левый операнд не определяет результат.
    /// </summary>
    private void EvaluateShortCircuit(BinaryOperationExpression expression)
    {
        VisitNode(expression.Left);

        // Результат && известен, если левый операнд ложен, а результат || — если истинен.
        bool decisiveValue = expression.Operation == BinaryOperation.LogicalOr;
        if (values.Peek().AsBool() == decisiveValue)
        {
            return;
        }

        values.Pop();
        VisitNode(expression.Right);
    }

    /// <summary>
    ///  Вычисляет выражение или выполняет инструкцию либо объявление, если узел есть.
    ///  Все вложенные узлы и тела функций выполняются через этот метод, поэтому переполнение стека проверяется в одном месте.
    /// </summary>
    /// <exception cref="RuntimeException">Если стека не хватает для вложенных вызовов функций или выражений.</exception>
    private void VisitNode(AstNode? node)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw new RuntimeException("переполнение стека вызовов");
        }

        node?.Accept(this);
    }

    /// <summary>
    ///  Выполняет инструкции по порядку, пока не встретится <c>return</c>.
    /// </summary>
    private void ExecuteStatements(IReadOnlyList<Statement> statements)
    {
        foreach (Statement statement in statements)
        {
            VisitNode(statement);
            if (isReturning || loopJump != LoopJump.None)
            {
                return;
            }
        }
    }

    /// <summary>
    ///  Вычисляет выражение и отбрасывает его значение, если оно есть.
    /// </summary>
    private void EvaluateAndDiscard(Expression expression)
    {
        VisitNode(expression);
        if (expression.ResultType is not null)
        {
            values.Pop();
        }
    }

    /// <summary>
    ///  Вычисляет условие ветвления или цикла.
    /// </summary>
    private bool EvaluateCondition(Expression condition)
    {
        VisitNode(condition);
        return values.Pop().AsBool();
    }

    /// <summary>
    ///  Выполняет одну итерацию тела цикла.
    /// </summary>
    /// <returns><c>false</c>, если цикл нужно завершить: выполнена инструкция break или return.</returns>
    private bool ExecuteLoopBody(BlockStatement body)
    {
        VisitNode(body);

        bool isBreak = loopJump == LoopJump.Break;
        loopJump = LoopJump.None;

        return !isBreak && !isReturning;
    }

    /// <summary>
    ///  Выполняет действие во вложенной области видимости переменных.
    /// </summary>
    private void ExecuteInNestedScope(Action action)
    {
        VariableScope outerScope = scope;
        scope = new VariableScope(outerScope);
        try
        {
            action();
        }
        finally
        {
            scope = outerScope;
        }
    }

    /// <summary>
    ///  Вызывает встроенную функцию, снимая со стека значения аргументов.
    /// </summary>
    private void CallBuiltin(string name, int argumentCount)
    {
        Value[] arguments = new Value[argumentCount];
        for (int i = argumentCount - 1; i >= 0; i--)
        {
            arguments[i] = values.Pop();
        }

        if (builtins.Call(name, arguments) is Value result)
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
        VariableScope callerScope = scope;
        scope = new VariableScope(parent: null);
        try
        {
            // Последний аргумент лежит на вершине стека, поэтому параметры получают значения в обратном порядке.
            for (int i = function.Parameters.Count - 1; i >= 0; i--)
            {
                VisitNode(function.Parameters[i]);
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