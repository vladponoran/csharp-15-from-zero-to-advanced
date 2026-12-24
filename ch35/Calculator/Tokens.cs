using System.Globalization;

namespace Calculator;

// The pieces of the input text: numbers, names and one-character symbols.
public closed record Token;
public sealed record Number(double Value) : Token;
public sealed record Word(string Text) : Token;
public sealed record Symbol(char Char) : Token;

public static class Lexer
{
    public static Token[] Tokenize(string text)
    {
        var tokens = new List<Token>();
        int i = 0;
        while (i < text.Length)
        {
            char c = text[i];
            switch (c)
            {
                case ' ' or '\t':
                    i++;
                    break;
                case (>= '0' and <= '9') or '.':
                    int start = i;
                    while (i < text.Length && text[i] is (>= '0' and <= '9') or '.')
                    {
                        i++;
                    }
                    tokens.Add(new Number(double.Parse(text[start..i], CultureInfo.InvariantCulture)));
                    break;
                case (>= 'a' and <= 'z') or (>= 'A' and <= 'Z'):
                    start = i;
                    while (i < text.Length && char.IsAsciiLetterOrDigit(text[i]))
                    {
                        i++;
                    }
                    tokens.Add(new Word(text[start..i]));
                    break;
                case '+' or '-' or '*' or '/' or '^' or '(' or ')':
                    tokens.Add(new Symbol(c));
                    i++;
                    break;
                default:
                    throw new FormatException($"unexpected character '{c}' at position {i}");
            }
        }
        return [.. tokens];
    }
}
