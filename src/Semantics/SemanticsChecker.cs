using Ast;

using Semantics.Passes;

namespace Semantics;

/// <summary>
///  Фасад проверки семантики: применяет к программе проходы в нужном порядке.
///  Каждый проход вычисляет атрибуты узлов AST, на которые опираются следующие проходы, и проверяет правила семантики.
/// </summary>
public class SemanticsChecker
{
    private readonly AbstractPass[] passes =
    [
        new ResolveNamesPass(),
        new CheckContextSensitiveRulesPass(),
        new ResolveTypesPass(),
        new CheckTypesPass(),
    ];

    /// <summary>
    ///  Проверяет семантику программы и вычисляет атрибуты её узлов.
    /// </summary>
    /// <exception cref="SemanticException">Если программа нарушает правило семантики.</exception>
    public void Check(ProgramNode program)
    {
        foreach (AbstractPass pass in passes)
        {
            program.Accept(pass);
        }
    }
}