namespace Rates;

public static class Limits
{
    public const int MaxGrams = 8000;
    public static readonly int MaxPieces = 5;

    public static string Greet(string name = "visitor") => $"Good morning, {name}!";

    public static string Label(int grams, bool fragile = false) => $"{grams} g{(fragile ? ", fragile" : "")}";
}
