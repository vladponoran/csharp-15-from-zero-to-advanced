namespace Rates;

public static class Limits
{
    public const int MaxGrams = 5000;
    public static readonly int MaxPieces = 3;

    public static string Greet(string name = "guest") => $"Welcome, {name}!";

    public static string Label(int grams) => $"{grams} g";
}
