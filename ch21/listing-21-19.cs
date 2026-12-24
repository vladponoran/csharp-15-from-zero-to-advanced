// Listing 21.19: how the compiler chooses an operator, and lifted operators
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Tag x = new Tag("new");
Tag y = new Tag("NEW");
object ox = x, oy = y;
Console.WriteLine($"Tag == Tag:       {x == y}");
Console.WriteLine($"object == object: {ox == oy}   (static types decide)");
Console.WriteLine($"Equals (virtual): {ox.Equals(oy)}");

Label l1 = new Label("new", "red");
Label l2 = new Label("new", "blue");
Console.WriteLine($"Label == Label:   {l1 == l2}   (Tag's operator, through the base class)");

Money? missing = null;
Money? five = new Money(5m);
Money ten = new Money(10m);
Console.WriteLine($"five + ten:       {five + ten}");
Console.WriteLine($"missing + ten:    {(missing + ten)?.ToString() ?? "null"}");
Console.WriteLine($"missing == null:  {missing == null}, five == ten: {five == ten}, five < ten: {five < ten}");
Console.WriteLine($"missing < ten:    {missing < ten}, missing >= ten: {missing >= ten}");
Console.WriteLine($"ten * 2:          {ten * 2}   (int converted to decimal)");

class Tag(string name)
{
    public string Name { get; } = name;

    public static bool operator ==(Tag? a, Tag? b) =>
        a is null ? b is null : b is not null && string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    public static bool operator !=(Tag? a, Tag? b) => !(a == b);
    public override bool Equals(object? obj) => obj is Tag other && this == other;
    public override int GetHashCode() => Name.ToUpperInvariant().GetHashCode();
}

class Label(string name, string color) : Tag(name)
{
    public string Color { get; } = color;
}

readonly struct Money(decimal amount)
{
    public decimal Amount { get; } = amount;
    public static Money operator +(Money a, Money b) => new Money(a.Amount + b.Amount);
    public static Money operator *(Money a, decimal factor) => new Money(a.Amount * factor);
    public static bool operator ==(Money a, Money b) => a.Amount == b.Amount;
    public static bool operator !=(Money a, Money b) => a.Amount != b.Amount;
    public static bool operator <(Money a, Money b) => a.Amount < b.Amount;
    public static bool operator >(Money a, Money b) => a.Amount > b.Amount;
    public static bool operator <=(Money a, Money b) => a.Amount <= b.Amount;
    public static bool operator >=(Money a, Money b) => a.Amount >= b.Amount;
    public override bool Equals(object? obj) => obj is Money other && this == other;
    public override int GetHashCode() => Amount.GetHashCode();
    public override string ToString() => $"{Amount:0.00} EUR";
}
