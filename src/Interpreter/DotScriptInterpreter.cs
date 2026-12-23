using Ast;

using Execution;

using Lexing;

using Parsing;

using Semantics;

namespace Interpreter;

/// <summary>
///  Интерпретатор языка DotScript: разбирает программу в AST, проверяет её семантику,
///  затем выполняет программу в заданном окружении.
/// </summary>
public class DotScriptInterpreter
{
    private readonly IEnvironment environment;

    public DotScriptInterpreter(IEnvironment environment)
    {
        this.environment = environment;
    }

    /// <summary>
    ///  Выполняет программу. При ошибке выводит сообщение в поток ошибок окружения.
    /// </summary>
    /// <returns><c>true</c>, если программа выполнена без ошибок.</returns>
    public bool Run(string sourceCode)
    {
        try
        {
            Parser parser = new(sourceCode);
            ProgramNode program = parser.ParseProgram();

            SemanticsChecker checker = new();
            checker.Check(program);

            AstEvaluator evaluator = new(new Builtins(environment));
            evaluator.Execute(program);
            return true;
        }
        catch (OutOfMemoryException)
        {
            // Лимит длины отдельного массива не ограничивает суммарную память программы.
            environment.WriteError("Ошибка выполнения: недостаточно памяти");
            return false;
        }
        catch (Exception exception) when (exception is LexicalException or SyntaxException or SemanticException or RuntimeException)
        {
            environment.WriteError(exception.Message);
            return false;
        }
    }
}