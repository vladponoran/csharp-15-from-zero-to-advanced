namespace Calculator;

// A recursive-descent parser. Each method takes the remaining tokens and returns
// the expression it read with the tokens after it; list patterns look at what comes next.
//   sum     = product { ("+" | "-") product }
//   product = unary { ("*" | "/") unary }
//   unary   = "-" unary | power
//   power   = atom [ "^" unary ]
//   atom    = number | name "(" sum ")" | name | "(" sum ")"
public static class Parser
{
    public static Expr Parse(string text) => Sum(Lexer.Tokenize(text)) switch
    {
        (var expr, []) => expr,
        (_, [var extra, ..]) => throw new FormatException($"{Describe(extra)} after the end of the expression"),
    };

    private static (Expr, Token[]) Sum(Token[] tokens)
    {
        var (left, rest) = Product(tokens);
        while (rest is [Symbol(var op and ('+' or '-')), .. var afterOp])
        {
            (Expr right, rest) = Product(afterOp);
            left = op == '+' ? new Add(left, right) : new Sub(left, right);
        }
        return (left, rest);
    }

    private static (Expr, Token[]) Product(Token[] tokens)
    {
        var (left, rest) = Unary(tokens);
        while (rest is [Symbol(var op and ('*' or '/')), .. var afterOp])
        {
            (Expr right, rest) = Unary(afterOp);
            left = op == '*' ? new Mul(left, right) : new Div(left, right);
        }
        return (left, rest);
    }

    private static (Expr, Token[]) Unary(Token[] tokens) => tokens switch
    {
        [Symbol('-'), .. var rest] => Map(Unary(rest), operand => new Neg(operand)),
        _ => Power(tokens),
    };

    // ^ binds to the right: 2^3^2 is 2^(3^2)
    private static (Expr, Token[]) Power(Token[] tokens)
    {
        var (atom, rest) = Atom(tokens);
        if (rest is [Symbol('^'), .. var afterOp])
        {
            var (exponent, after) = Unary(afterOp);
            return (new Pow(atom, exponent), after);
        }
        return (atom, rest);
    }

    private static (Expr, Token[]) Atom(Token[] tokens) => tokens switch
    {
        [Number(var value), .. var rest] => (new Num(value), rest),
        [Word(var function), Symbol('('), .. var rest] => Closed(Sum(rest), inner => new Call(function, inner)),
        [Word(var name), .. var rest] => (new Var(name), rest),
        [Symbol('('), .. var rest] => Closed(Sum(rest), inner => inner),
        [var token, ..] => throw new FormatException($"{Describe(token)} where an operand was expected"),
        [] => throw new FormatException("the expression ends too early"),
    };

    // After an opening parenthesis and a sum, the next token must close it.
    private static (Expr, Token[]) Closed((Expr, Token[]) inside, Func<Expr, Expr> wrap) => inside switch
    {
        (var expr, [Symbol(')'), .. var rest]) => (wrap(expr), rest),
        (_, [var token, ..]) => throw new FormatException($"expected ')' but found {Describe(token)}"),
        (_, []) => throw new FormatException("a ')' is missing"),
    };

    private static (Expr, Token[]) Map((Expr Expr, Token[] After) result, Func<Expr, Expr> wrap) => (wrap(result.Expr), result.After);

    private static string Describe(Token token) => token switch
    {
        Number(var value) => $"the number {value}",
        Word(var text) => $"the name '{text}'",
        Symbol(var c) => $"the symbol '{c}'",
    };
}
