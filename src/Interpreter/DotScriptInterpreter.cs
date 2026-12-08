using Ast;

using Execution;

using Lexing;

using Parsing;

namespace Interpreter;

/// <summary>
///  Интерпретатор языка DotScript: разбирает программу в AST, затем выполняет её в заданном окружении.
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

            AstEvaluator evaluator = new(new Builtins(environment));
            evaluator.Execute(program);
            return true;
        }
        catch (Exception exception) when (exception is LexicalException or SyntaxException or RuntimeException)
        {
            environment.WriteError(exception.Message);
            return false;
        }
    }
}