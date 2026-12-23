using System.Diagnostics;
using System.Text;

using Xunit;

namespace Interpreter.Specs;

/// <summary>
///  Тесты точки входа консольного интерпретатора.
///  Подменяют стандартные потоки, поэтому выполняются последовательно в одной коллекции.
/// </summary>
[Collection(nameof(ProgramTest))]
public sealed class ProgramTest : IDisposable
{
    private readonly TextReader originalIn = Console.In;
    private readonly TextWriter originalOut = Console.Out;
    private readonly TextWriter originalError = Console.Error;
    private readonly StringWriter output = new();
    private readonly StringWriter error = new();
    private readonly string sourcePath = Path.GetTempFileName();

    public ProgramTest()
    {
        Console.SetOut(output);
        Console.SetError(error);
    }

    public void Dispose()
    {
        Console.SetIn(originalIn);
        Console.SetOut(originalOut);
        Console.SetError(originalError);
        output.Dispose();
        error.Dispose();
        File.Delete(sourcePath);
    }

    [Fact]
    public void Runs_program_from_file_with_console_input()
    {
        File.WriteAllText(sourcePath, "println(readInt() * 2);");
        Console.SetIn(new StringReader("21\n"));

        int exitCode = Program.Run([sourcePath]);

        Assert.Equal(0, exitCode);
        Assert.Equal("42\n", output.ToString());
        Assert.Equal(string.Empty, error.ToString());
    }

    [Fact]
    public void Reports_program_error_to_stderr()
    {
        File.WriteAllText(sourcePath, "println(1 / 0);");

        int exitCode = Program.Run([sourcePath]);

        Assert.Equal(1, exitCode);
        Assert.Equal(string.Empty, output.ToString());
        Assert.Equal("Ошибка выполнения: деление на ноль" + Environment.NewLine, error.ToString());
    }

    [Fact]
    public async Task Process_reads_and_writes_utf8()
    {
        await File.WriteAllTextAsync(sourcePath, "let s: str = readStr(); println(len(s)); println(s); 1 / 0;");
        ProcessStartInfo startInfo = new("dotnet", [typeof(Program).Assembly.Location, sourcePath])
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };

        using Process process = Process.Start(startInfo)!;
        await process.StandardInput.WriteAsync("Привет🙂\n");
        process.StandardInput.Close();
        string actualOutput = await process.StandardOutput.ReadToEndAsync();
        string actualError = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        Assert.Equal("7\nПривет🙂\n", actualOutput);
        Assert.Equal("Ошибка выполнения: деление на ноль" + Environment.NewLine, actualError);
        Assert.Equal(1, process.ExitCode);
    }

    [Fact]
    public void Reports_empty_path()
    {
        int exitCode = Program.Run([string.Empty]);

        Assert.Equal(1, exitCode);
        Assert.StartsWith("Не удалось прочитать файл ''", error.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(GetDeepProgramsData))]
    public void Reports_too_deep_nesting(string code, string expectedReason)
    {
        File.WriteAllText(sourcePath, code);

        int exitCode = Program.Run([sourcePath]);

        Assert.Equal(1, exitCode);
        Assert.EndsWith(expectedReason + Environment.NewLine, error.ToString(), StringComparison.Ordinal);
    }

    public static TheoryData<string, string> GetDeepProgramsData()
    {
        const int depth = 100_000;
        const string tooDeep = "слишком глубокая вложенность";
        string openParentheses = new('(', depth);
        string closeParentheses = new(')', depth);

        return new TheoryData<string, string>
        {
            { $"println({openParentheses}1{closeParentheses});", tooDeep },
            { new string('-', depth) + "1;", tooDeep },
            { new string('{', depth) + new string('}', depth), tooDeep },
            { string.Concat(Enumerable.Repeat("x = ", depth)) + "1;", tooDeep },
            { "if (true) { }" + string.Concat(Enumerable.Repeat(" else if (true) { }", depth)), tooDeep },

            // Сумма разбирается без рекурсии, но её дерево глубокое, поэтому ошибку обнаруживает проверка семантики.
            { "1" + string.Concat(Enumerable.Repeat(" + 1", depth)) + ";", tooDeep },
        };
    }

    [Fact]
    public void Requires_exactly_one_argument()
    {
        int exitCode = Program.Run([]);

        Assert.Equal(1, exitCode);
        Assert.StartsWith("Использование: dotscript", error.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void Reports_unreadable_file()
    {
        string missingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "missing.ds");

        int exitCode = Program.Run([missingPath]);

        Assert.Equal(1, exitCode);
        Assert.StartsWith($"Не удалось прочитать файл '{missingPath}'", error.ToString(), StringComparison.Ordinal);
    }
}