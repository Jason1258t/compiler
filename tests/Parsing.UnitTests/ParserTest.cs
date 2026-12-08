using Ast;

using Parsing.UnitTests.Helpers;

using Xunit;

namespace Parsing.UnitTests;

public class ParserTest
{
    [Theory]
    [MemberData(nameof(GetExpressionsData))]
    public void Builds_ast_for_expressions(string code, string expected)
    {
        Parser parser = new(code);

        ProgramNode program = parser.ParseProgram();

        Assert.Equal(expected, AstPrinter.Print(program));
    }

    [Theory]
    [MemberData(nameof(GetStatementsData))]
    public void Builds_ast_for_statements(string code, string expected)
    {
        Parser parser = new(code);

        ProgramNode program = parser.ParseProgram();

        Assert.Equal(expected, AstPrinter.Print(program));
    }

    [Theory]
    [MemberData(nameof(GetFunctionsData))]
    public void Builds_ast_for_functions(string code, string expected)
    {
        Parser parser = new(code);

        ProgramNode program = parser.ParseProgram();

        Assert.Equal(expected, AstPrinter.Print(program));
    }

    [Theory]
    [MemberData(nameof(GetSyntaxErrorsData))]
    public void Reports_syntax_error_position(string code, int line, int column)
    {
        Parser parser = new(code);

        SyntaxException exception = Assert.Throws<SyntaxException>(() => parser.ParseProgram());

        Assert.Equal((line, column), (exception.Line, exception.Column));
    }

    public static TheoryData<string, string> GetExpressionsData()
    {
        return new TheoryData<string, string>
        {
            { "42;", "42;" },
            { "x;", "x;" },
            { "1 + 2 * 3;", "(1 + (2 * 3));" },
            { "(1 + 2) * 3;", "((1 + 2) * 3);" },
            { "10 - 3 - 2;", "((10 - 3) - 2);" },
            { "8 / 4 % 3 * 2;", "(((8 / 4) % 3) * 2);" },
            { "--5;", "(-(-5));" },
            { "-x * y;", "((-x) * y);" },
            { "x = 1;", "(x = 1);" },
            { "a = b = c + 1;", "(a = (b = (c + 1)));" },
            { "(x) = 1;", "(x = 1);" },
            { "x + (y = 2);", "(x + (y = 2));" },
            { "f();", "f();" },
            { "f(1, g(x), -y);", "f(1, g(x), (-y));" },
            { "max(a = 1, b);", "max((a = 1), b);" },
        };
    }

    public static TheoryData<string, string> GetStatementsData()
    {
        return new TheoryData<string, string>
        {
            { string.Empty, string.Empty },
            { "let x: int = 5;", "let x: int = 5;" },
            { "let x: int = y = 2 * 3;", "let x: int = (y = (2 * 3));" },
            { "1; 2;", "1; 2;" },
            { "{}", "{ }" },
            { "{ let x: int = 1; { x; } }", "{ let x: int = 1; { x; } }" },
        };
    }

    public static TheoryData<string, string> GetFunctionsData()
    {
        return new TheoryData<string, string>
        {
            { "fn f() {}", "fn f() { }" },
            { "fn f(): int { return 1; }", "fn f(): int { return 1; }" },
            { "fn f(a: int, b: int): int { return a + b; }", "fn f(a: int, b: int): int { return (a + b); }" },
            { "fn f(x: int) { { return; } }", "fn f(x: int) { { return; } }" },
            { "f(); fn f() {} 1;", "fn f() { } f(); 1;" },
        };
    }

    public static TheoryData<string, int, int> GetSyntaxErrorsData()
    {
        return new TheoryData<string, int, int>
        {
            { "1 = 2;", 1, 3 },
            { "let x: int = 1", 1, 15 },
            { "return;", 1, 1 },
            { "fn f() {}\nreturn;", 2, 1 },
            { "fn f() {\n  fn g() {}\n}", 2, 3 },
        };
    }
}