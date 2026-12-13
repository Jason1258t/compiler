using Ast.Attributes;

namespace Ast.Statements;

/// <summary>
///  Базовый класс для узлов инструкций.
/// </summary>
public abstract class Statement : AstNode
{
    private AstAttribute<bool> alwaysReturns;

    /// <summary>
    ///  Истина, если выполнение инструкции всегда завершается инструкцией <c>return</c>.
    ///  Вычисляется при проверке семантики.
    /// </summary>
    public bool AlwaysReturns
    {
        get => alwaysReturns.Get();
        set => alwaysReturns.Set(value);
    }
}