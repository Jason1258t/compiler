using Execution;

namespace Interpreter;

/// <summary>
///  Окружение, связанное со стандартными потоками ввода, вывода и ошибок.
/// </summary>
public class ConsoleEnvironment : IEnvironment
{
    public string? ReadLine()
    {
        // При чтении в UTF-16 Windows может передать Ctrl+Z как обычный символ.
        string? line = Console.In.ReadLine();
        return line == "\u001A" ? null : line;
    }

    public void Write(string text)
    {
        Console.Out.Write(text);
    }

    public void WriteError(string message)
    {
        Console.Error.WriteLine(message);
    }
}