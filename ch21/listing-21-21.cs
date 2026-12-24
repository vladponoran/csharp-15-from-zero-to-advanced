// Listing 21.21: static ++ and --, on a struct and on a class
Edition e = new Edition(1);
Edition before = e++;               // the old value is kept, then e is replaced
Console.WriteLine($"postfix: before = {before}, e = {e}");
Edition after = ++e;                // e is replaced, then the new value is used
Console.WriteLine($"prefix:  after = {after}, e = {e}");
e--;
Console.WriteLine($"e-- leaves {e}");

GoodCounter good = new GoodCounter();
GoodCounter goodAlias = good;
good++;
Console.WriteLine($"class returning a new object: good = {good.Value}, alias = {goodAlias.Value}, same object: {ReferenceEquals(good, goodAlias)}");

BadCounter bad = new BadCounter();
BadCounter old = bad++;
Console.WriteLine($"class changing the operand:   bad = {bad.Value}, old = {old.Value}, same object: {ReferenceEquals(bad, old)}");

readonly struct Edition(int number)
{
    public int Number { get; } = number;
    public static Edition operator ++(Edition e) => new Edition(e.Number + 1);
    public static Edition operator --(Edition e) => new Edition(e.Number - 1);
    public override string ToString() => $"edition {Number}";
}

class GoodCounter
{
    public int Value { get; private init; }
    public static GoodCounter operator ++(GoodCounter c) => new GoodCounter { Value = c.Value + 1 };
}

class BadCounter
{
    public int Value { get; private set; }
    public static BadCounter operator ++(BadCounter c)
    {
        c.Value++;                   // wrong: changes the object that the postfix form must return unchanged
        return c;
    }
}
