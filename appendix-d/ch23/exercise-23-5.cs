// Exercise 23.5: operators for a money type from another library
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Amount price = new Amount(12.40m, "EUR");
Amount shipping = new Amount(3.95m, "EUR");
Amount total = price + shipping;
Console.WriteLine($"{price} + {shipping} = {total}");
Console.WriteLine($"3 x {price} = {price * 3}, {total} - {price} = {total - price}");
Console.WriteLine($"{price} < {total}: {price < total}, {price} >= {total}: {price >= total}");

Amount sum = Amount.Zero("EUR");
Amount[] items = [new Amount(5m, "EUR"), new Amount(7.25m, "EUR"), new Amount(0.75m, "EUR")];
foreach (Amount item in items) sum += item;      // += uses the extension +
Console.WriteLine($"sum of items: {sum}");

try
{
    Console.WriteLine(price + new Amount(10m, "USD"));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

Amount again = new Amount(12.40m, "EUR");
Console.WriteLine($"price == again: {price == again}, Same: {price.Same(again)}");

// The vendor's class: immutable, no operators
sealed class Amount(decimal value, string currency)
{
    public decimal Value => value;
    public string Currency => currency;
    public override string ToString() => $"{value:F2} {currency}";
}

static class AmountOperators
{
    extension(Amount amount)
    {
        public bool Same(Amount other) => amount.Value == other.Value && amount.Currency == other.Currency;
    }

    extension(Amount)
    {
        public static Amount Zero(string currency) => new Amount(0m, currency);

        public static Amount operator +(Amount left, Amount right) =>
            new Amount(left.Value + right.Value, CommonCurrency(left, right));

        public static Amount operator -(Amount left, Amount right) =>
            new Amount(left.Value - right.Value, CommonCurrency(left, right));

        public static Amount operator *(Amount amount, int count) => new Amount(amount.Value * count, amount.Currency);

        public static bool operator <(Amount left, Amount right) => Compare(left, right) < 0;
        public static bool operator >(Amount left, Amount right) => Compare(left, right) > 0;
        public static bool operator <=(Amount left, Amount right) => Compare(left, right) <= 0;
        public static bool operator >=(Amount left, Amount right) => Compare(left, right) >= 0;
    }

    private static string CommonCurrency(Amount left, Amount right) =>
        left.Currency == right.Currency
            ? left.Currency
            : throw new InvalidOperationException($"cannot combine {left.Currency} and {right.Currency}");

    private static int Compare(Amount left, Amount right)
    {
        _ = CommonCurrency(left, right);         // throws for different currencies
        return left.Value.CompareTo(right.Value);
    }
}
