using Ast.Attributes;
using Ast.Declarations;

namespace Ast.Expressions;

/// <summary>
///  Вызов встроенной или пользовательской функции со списком аргументов.
/// </summary>
public sealed class FunctionCallExpression : Expression
{
    private AstAttribute<AbstractFunctionDeclaration> function;

    public FunctionCallExpression(string name, IReadOnlyList<Expression> arguments)
    {
        Name = name;
        Arguments = arguments;
    }

    public string Name { get; }

    public IReadOnlyList<Expression> Arguments { get; }

    /// <summary>
    ///  Объявление вызываемой функции: <see cref="FunctionDeclaration"/> либо <see cref="BuiltinFunction"/>.
    ///  Вычисляется при проверке семантики.
    /// </summary>
    public AbstractFunctionDeclaration Function
    {
        get => function.Get();
        set => function.Set(value);
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}