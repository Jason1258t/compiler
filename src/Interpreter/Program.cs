using System.Text;

namespace Interpreter;

/// <summary>
///  Точка входа консольного интерпретатора: <c>dotscript &lt;путь к файлу&gt;</c>.
/// </summary>
public static class Program
{
    private const int ErrorExitCode = 1;

    public static int Main(string[] args)
    {
        Encoding originalInputEncoding = Console.InputEncoding;
        Encoding originalOutputEncoding = Console.OutputEncoding;
        try
        {
            UseUnicode();
            return Run(args);
        }
        finally
        {
            // Обе кодировки сохраняются в окне консоли после завершения программы.
            Console.InputEncoding = originalInputEncoding;
            Console.OutputEncoding = originalOutputEncoding;
        }
    }

    /// <summary>
    ///  Выполняет программу из файла со стандартными потоками, не меняя их кодировку.
    /// </summary>
    /// <returns>Код возврата процесса.</returns>
    public static int Run(string[] args)
    {
        ConsoleEnvironment environment = new();
        if (args.Length != 1)
        {
            environment.WriteError("Использование: dotscript <путь к файлу>");
            return ErrorExitCode;
        }

        string sourceCode;
        try
        {
            sourceCode = File.ReadAllText(args[0]);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            environment.WriteError($"Не удалось прочитать файл '{args[0]}': {exception.Message}");
            return ErrorExitCode;
        }

        DotScriptInterpreter interpreter = new(environment);
        return interpreter.Run(sourceCode) ? 0 : ErrorExitCode;
    }

    /// <summary>
    ///  Включает Unicode в стандартных потоках: в Windows кодировка по умолчанию зависит от языка системы
    ///  и не содержит всех символов, допустимых в строках языка.
    /// </summary>
    private static void UseUnicode()
    {
        // Ввод из файла или канала читается в UTF-8. Окно консоли Windows надёжно передаёт символы Unicode только в UTF-16.
        bool isWindowsConsole = OperatingSystem.IsWindows() && !Console.IsInputRedirected;
        Console.InputEncoding = isWindowsConsole ? Encoding.Unicode : Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
    }
}