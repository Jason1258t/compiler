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

    [Theory]
    [MemberData(nameof(GetReadFunctionsData))]
    public void Ctrl_z_on_its_own_line_ends_input(string function)
    {
        File.WriteAllText(sourcePath, $"println({function}());");
        Console.SetIn(new StringReader("\u001A\r\n42\n"));

        int exitCode = Program.Run([sourcePath]);

        Assert.Equal(1, exitCode);
        Assert.Empty(output.ToString());
        Assert.Equal("Ошибка выполнения: ввод закончился" + Environment.NewLine, error.ToString());
    }

    public static TheoryData<string> GetReadFunctionsData()
    {
        return new TheoryData<string>
        {
            "readStr",
            "readInt",
            "readFloat",
        };
    }

    [Fact]
    public void Ctrl_z_inside_a_line_is_data()
    {
        File.WriteAllText(sourcePath, "print(readStr());");
        Console.SetIn(new StringReader("a\u001Ab\n"));

        int exitCode = Program.Run([sourcePath]);

        Assert.Equal(0, exitCode);
        Assert.Equal("a\u001Ab", output.ToString());
    }

    [Theory]
    [MemberData(nameof(GetEncodingRestorationData))]
    public void Main_restores_both_encodings(string code, int expectedExitCode)
    {
        File.WriteAllText(sourcePath, code);
        Encoding inputEncoding = Console.InputEncoding;
        Encoding outputEncoding = Console.OutputEncoding;
        int exitCode;
        int actualInputCodePage;
        int actualOutputCodePage;
        try
        {
            Encoding legacy = CodePagesEncodingProvider.Instance.GetEncoding(866)!;
            Console.InputEncoding = legacy;
            Console.OutputEncoding = legacy;

            exitCode = Program.Main([sourcePath]);
            actualInputCodePage = Console.InputEncoding.CodePage;
            actualOutputCodePage = Console.OutputEncoding.CodePage;
        }
        finally
        {
            Console.InputEncoding = inputEncoding;
            Console.OutputEncoding = outputEncoding;
        }

        Assert.Equal(expectedExitCode, exitCode);
        Assert.Equal(866, actualInputCodePage);
        Assert.Equal(866, actualOutputCodePage);
    }

    public static TheoryData<string, int> GetEncodingRestorationData()
    {
        return new TheoryData<string, int>
        {
            { "1;", 0 },
            { "1 / 0;", 1 },
        };
    }

    [Fact]
    public async Task Process_reports_insufficient_memory_for_multiple_arrays()
    {
        await File.WriteAllTextAsync(sourcePath, """
            let a: int[] = newArray(2000000, 7);
            println(a[0]);
            let b: int[] = newArray(2000000, 8);
            println(a[0] + b[0]);
            """);
        ProcessStartInfo startInfo = new("dotnet", [typeof(Program).Assembly.Location, sourcePath])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };

        // Два массива по 48 МБ вместе не помещаются в кучу размером 64 МиБ.
        startInfo.Environment["DOTNET_GCHeapHardLimit"] = "4000000";
        using Process process = Process.Start(startInfo)!;
        string actualOutput = await process.StandardOutput.ReadToEndAsync();
        string actualError = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        Assert.Equal("7\n", actualOutput);
        Assert.Equal("Ошибка выполнения: недостаточно памяти" + Environment.NewLine, actualError);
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