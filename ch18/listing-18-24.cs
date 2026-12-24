// Listing 18.24: a static abstract member of .NET itself: IParsable<T>.Parse
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] numbers = ParseAll<int>("4 8 15 16 23 42");
double[] lengths = ParseAll<double>("2.5 0.75 1e3");
decimal[] prices = ParseAll<decimal>("19.99 5 0.10");

Console.WriteLine(string.Join(" | ", numbers));
Console.WriteLine(string.Join(" | ", lengths));
Console.WriteLine(string.Join(" | ", prices));

// One method for every type that implements IParsable<T>: int, double, decimal, DateTime and many more.
static T[] ParseAll<T>(string text) where T : IParsable<T>
{
    string[] parts = text.Split(' ');
    T[] values = new T[parts.Length];
    for (int i = 0; i < parts.Length; i++)
    {
        values[i] = T.Parse(parts[i], CultureInfo.InvariantCulture);   // a static method, chosen by T
    }
    return values;
}
