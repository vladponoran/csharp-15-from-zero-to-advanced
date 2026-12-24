// Listing 13.17: an immutable class: sharing without surprises
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// A mutable class: two variables that share one object see each other's changes
MutablePrice shared = new MutablePrice(10m);
MutablePrice alias = shared;
alias.Increase(5m);
Console.WriteLine($"mutable:   shared = {shared.GetAmount():F2}, alias = {alias.GetAmount():F2}");

// An immutable class: an "operation" returns a new object, the old one never changes
Money price = new Money(10m, "EUR");
Money sameObject = price;
sameObject = sameObject.Add(new Money(5m, "EUR"));
Console.WriteLine($"immutable: price = {price.Describe()}, sameObject = {sameObject.Describe()}");
Console.WriteLine($"different objects now: {!object.ReferenceEquals(price, sameObject)}");

Money total = price.Add(new Money(2.50m, "EUR")).Multiply(3).Add(new Money(0.05m, "EUR"));
Console.WriteLine($"chained: {total.Describe()}, price is still {price.Describe()}");

try
{
    price.Add(new Money(1m, "USD"));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"refused: {e.Message}");
}

class MutablePrice
{
    private decimal amount;

    public MutablePrice(decimal amount)
    {
        this.amount = amount;
    }

    public decimal GetAmount() => amount;

    public void Increase(decimal delta)
    {
        amount += delta;
    }
}

class Money
{
    private readonly decimal amount;                // readonly: set only by the constructor
    private readonly string currency;               // string is itself immutable

    public Money(decimal amount, string currency)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        this.amount = amount;
        this.currency = currency;
    }

    public decimal GetAmount() => amount;

    public string GetCurrency() => currency;

    public Money Add(Money other)
    {
        if (other.currency != currency)
        {
            throw new InvalidOperationException($"Cannot add {other.currency} to {currency}.");
        }
        return new Money(amount + other.amount, currency);
    }

    public Money Multiply(int factor) => new Money(amount * factor, currency);

    public string Describe() => $"{amount:F2} {currency}";
}
