// Exercise 18.5: currencies described by static abstract members
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

decimal[] prices = [19.999m, 5m, 0.125m];
Console.WriteLine(Describe<Euro>(prices));
Console.WriteLine(Describe<UsDollar>(prices));
Console.WriteLine(Describe<Yen>([1980m, 250.5m]));

static string Format<T>(decimal amount) where T : ICurrency =>
    $"{T.Symbol ?? T.Code + " "}{Math.Round(amount, T.Decimals).ToString("F" + T.Decimals)}";

static string Describe<T>(decimal[] amounts) where T : ICurrency
{
    decimal total = 0;
    string list = "";
    foreach (decimal amount in amounts)
    {
        total += Math.Round(amount, T.Decimals);
        list += Format<T>(amount) + " ";
    }
    return $"{T.Code}: {list}= {Format<T>(total)}";
}

interface ICurrency
{
    static abstract string Code { get; }
    static abstract int Decimals { get; }
    static virtual string? Symbol => null;          // null: write the code instead
}

class Euro : ICurrency
{
    public static string Code => "EUR";
    public static int Decimals => 2;
    public static string Symbol => "€";
}

class UsDollar : ICurrency
{
    public static string Code => "USD";
    public static int Decimals => 2;
}

class Yen : ICurrency
{
    public static string Code => "JPY";
    public static int Decimals => 0;
    public static string Symbol => "¥";
}
