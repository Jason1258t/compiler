using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using Semantics.Symbols;

namespace Semantics.Passes;

/// <summary>
///  Связывает имена переменных и функций с их объявлениями по правилам областей видимости.
///  Вычисляет атрибуты <see cref="VariableAccessExpression.Variable"/>, <see cref="AssignmentExpression.Variable"/>
///  и <see cref="FunctionCallExpression.Function"/>.
///  Проверяет, что имена объявлены и что объявления не повторяются.
/// </summary>
public sealed class ResolveNamesPass : AbstractPass
{
    /// <summary>
    ///  Встроенные и пользовательские функции: они видны во всей программе.
    /// </summary>
    private readonly Dictionary<string, AbstractFunctionDeclaration> functions = [];

    /// <summary>
    ///  Текущая область видимости переменных.
    /// </summary>
    private VariableSymbols variables = new(parent: null);

    public ResolveNamesPass()
    {
        foreach (BuiltinFunction function in BuiltinFunctions.All)
        {
            functions.Add(function.Name, function);
        }
    }

    public override void Visit(ProgramNode program)
    {
        // Функции объявляются до обхода программы, поэтому их можно вызывать до места объявления.
        foreach (FunctionDeclaration function in program.Functions)
        {
            if (!functions.TryAdd(function.Name, function))
            {
                throw new SemanticException(SemanticErrors.DuplicateFunction(function.Name));
            }
        }

        base.Visit(program);
    }

    public override void Visit(VariableAccessExpression expression)
    {
        base.Visit(expression);
        expression.Variable = FindVariable(expression.Name);
    }

    public override void Visit(AssignmentExpression expression)
    {
        base.Visit(expression);
        expression.Variable = FindVariable(expression.VariableName);
    }

    public override void Visit(FunctionCallExpression expression)
    {
        base.Visit(expression);
        expression.Function = functions.GetValueOrDefault(expression.Name)
            ?? throw new SemanticException(SemanticErrors.UndeclaredFunction(expression.Name));
    }

    public override void Visit(BlockStatement statement)
    {
        VisitInScope(new VariableSymbols(variables), () => base.Visit(statement));
    }

    public override void Visit(ForStatement statement)
    {
        // Переменная из инициализации видна в условии, шаге и теле цикла, но не после цикла.
        VisitInScope(new VariableSymbols(variables), () => base.Visit(statement));
    }

    public override void Visit(VariableDeclaration declaration)
    {
        // Выражение инициализации обходится до объявления, поэтому не видит объявляемую переменную.
        base.Visit(declaration);
        if (!variables.TryDeclare(declaration))
        {
            throw new SemanticException(SemanticErrors.DuplicateVariable(declaration.Name));
        }
    }

    public override void Visit(ParameterDeclaration declaration)
    {
        base.Visit(declaration);

        // Параметры обходятся только в составе объявления функции.
        FunctionDeclaration function = CurrentFunction
            ?? throw new InvalidOperationException("Параметр находится вне объявления функции");

        if (!variables.TryDeclare(declaration))
        {
            throw new SemanticException(SemanticErrors.DuplicateParameter(function.Name, declaration.Name));
        }
    }

    public override void Visit(FunctionDeclaration declaration)
    {
        // Тело функции не видит внешних переменных.
        VisitInScope(new VariableSymbols(parent: null), () => base.Visit(declaration));
    }

    protected override void VisitFunctionBody(BlockStatement body)
    {
        // Параметры и переменные тела функции находятся в одной области видимости,
        // поэтому тело обходится методом базового класса, без новой области видимости блока.
        base.Visit(body);
    }

    private AbstractVariableDeclaration FindVariable(string name)
    {
        return variables.Find(name) ?? throw new SemanticException(SemanticErrors.UndeclaredVariable(name));
    }

    private void VisitInScope(VariableSymbols scope, Action visit)
    {
        VariableSymbols outerScope = variables;
        variables = scope;
        try
        {
            visit();
        }
        finally
        {
            variables = outerScope;
        }
    }
}