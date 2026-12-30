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
            { "-[2, 3][1] + 4;", "((-[2, 3][1]) + 4);" },
            { "f()[i + 1];", "f()[(i + 1)];" },
            { "a[0] = 2;", "(a[0] = 2);" },
            { "a[i + 1] = b[0] = x;", "(a[(i + 1)] = (b[0] = x));" },
            { "x = a[0] = 1;", "(x = (a[0] = 1));" },
            { "(a[0]) = 2;", "(a[0] = 2);" },
            { "f()[0] = 2;", "(f()[0] = 2);" },
            { "\"\";", "\"\";" },
            { "\"a\" + \"b\" == \"ab\";", "((\"a\" + \"b\") == \"ab\");" },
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
            { "1.5;", "1.5;" },
            { "-2.5 * x;", "((-2.5) * x);" },
            { "true;", "true;" },
            { "false;", "false;" },
            { "!x;", "(!x);" },
            { "!!x;", "(!(!x));" },
            { "-!x;", "(-(!x));" },
            { "a < b;", "(a < b);" },
            { "a + 1 <= b * 2;", "((a + 1) <= (b * 2));" },
            { "a > b == c >= d;", "((a > b) == (c >= d));" },
            { "a == b != c;", "((a == b) != c);" },
            { "a && b || c && d;", "((a && b) || (c && d));" },
            { "a || b || c;", "((a || b) || c);" },
            { "a && b && c;", "((a && b) && c);" },
            { "!a && b == c;", "((!a) && (b == c));" },
            { "x = a < b || !c;", "(x = ((a < b) || (!c)));" },
        };
    }

    public static TheoryData<string, string> GetStatementsData()
    {
        return new TheoryData<string, string>
        {
            { string.Empty, string.Empty },
            { "type Scores = int[]; let a: Scores = int[];", "let a: int[] = int[];" },
            { "let s: str = \"abc\";", "let s: str = \"abc\";" },
            { "let x: int = 5;", "let x: int = 5;" },
            { "let b: bool = true;", "let b: bool = true;" },
            { "let f: float = 0.5;", "let f: float = 0.5;" },
            { "let x: int = y = 2 * 3;", "let x: int = (y = (2 * 3));" },
            { "1; 2;", "1; 2;" },
            { "{}", "{ }" },
            { "{ let x: int = 1; { x; } }", "{ let x: int = 1; { x; } }" },
            { "if (a) { }", "if (a) { }" },
            { "if (a < b) { x; } else { y; }", "if ((a < b)) { x; } else { y; }" },
            { "if (a) { } else if (b) { } else { }", "if (a) { } else if (b) { } else { }" },
            { "if (a) { if (b) { } else { } }", "if (a) { if (b) { } else { } }" },
            { "while (a) { break; continue; }", "while (a) { break; continue; }" },
            { "for (let i: int = 0; i < n; i = i + 1) { }", "for (let i: int = 0; (i < n); (i = (i + 1))) { }" },
            { "for (i = 0; i < n; ) { }", "for ((i = 0); (i < n);) { }" },
            { "for (; true; ) { }", "for (; true;) { }" },
        };
    }

    public static TheoryData<string, string> GetFunctionsData()
    {
        return new TheoryData<string, string>
        {
            { "fn f() {}", "fn f() { }" },
            { "fn f(s: str): str { return s; }", "fn f(s: str): str { return s; }" },
            { "fn f(): int { return 1; }", "fn f(): int { return 1; }" },
            { "fn f(a: int, b: int): int { return a + b; }", "fn f(a: int, b: int): int { return (a + b); }" },
            { "fn f(x: int) { { return; } }", "fn f(x: int) { { return; } }" },
            { "fn f(a: bool, b: int): bool { return a; }", "fn f(a: bool, b: int): bool { return a; }" },
            { "f(); fn f() {} 1;", "fn f() { } f(); 1;" },
        };
    }

    public static TheoryData<string, int, int> GetSyntaxErrorsData()
    {
        return new TheoryData<string, int, int>
        {
            { "1 = 2;", 1, 3 },
            { "a[0] + 1 = 2;", 1, 10 },
            { "-a[0] = 2;", 1, 7 },
            { "[];", 1, 2 },
            { "let a: int[][] = int[];", 1, 13 },
            { "let a: Scores = [1]; type Scores = int[];", 1, 8 },
            { "type Scores = int[];\ntype Scores = str[];", 2, 6 },
            { "let x: int = 1", 1, 15 },
            { "return;", 1, 1 },
            { "fn f() {}\nreturn;", 2, 1 },
            { "fn f() {\n  fn g() {}\n}", 2, 3 },
            { "if (a)\nx;", 2, 1 },
            { "for (;;) {}", 1, 7 },
            { "while (a) {\n  break\n}", 3, 1 },
        };
    }
}