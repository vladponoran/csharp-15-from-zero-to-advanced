// Listing 34.15: positional patterns that the compiler refuses (build only)
var point = new Point(1, 2);
var wrapper = new Wrapper(7);
var plain = new Plain();
var twice = new Twice();
(int Copies, int OnLoan) stock = (3, 1);

// The number of subpatterns chooses the Deconstruct; there must be one with that many out parameters
Console.WriteLine(point is (1, 2, 3));
Console.WriteLine(plain is (1, 2));
Console.WriteLine(stock is (3, 1, 0));

// Names are checked against Deconstruct's parameters, or the tuple's elements, in their order
Console.WriteLine(point is (X: 1, Z: 2));
Console.WriteLine(stock is (OnLoan: 1, Copies: 3));

// Two Deconstruct methods with the same number of parameters make every positional pattern ambiguous
Console.WriteLine(twice is (0, 0));

// One value in parentheses is a parenthesized pattern, not a positional one
Console.WriteLine(wrapper is (7));

record Point(int X, int Y);
record Wrapper(int Value);
class Plain { }
class Twice
{
    public void Deconstruct(out int a, out int b) => (a, b) = (0, 0);
    public void Deconstruct(out string a, out string b) => (a, b) = ("", "");
}
