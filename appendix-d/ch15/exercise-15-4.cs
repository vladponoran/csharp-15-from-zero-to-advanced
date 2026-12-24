// Exercise 15.4: const or static readonly? The corrected class
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine(Shop.Describe(0));
Console.WriteLine(Shop.Describe(Shop.MaxQuantity));
Console.WriteLine(Shop.Describe(3));
Console.WriteLine(Shop.Price(3));
Console.WriteLine(Shop.Price(3, 0.5m));
Console.WriteLine($"sizes: {string.Join(", ", Shop.GetSizes())}, opened in a .NET {Shop.RuntimeMajor} process");

static class Shop
{
    public const int MaxQuantity = 10;              // used as a case label: must be const
    public const decimal UnitPrice = 4.50m;         // decimal can be const
    public const decimal NoDiscount = 0m;           // used as a default value: must be const
    public const string Name = "Corner Shop";
    public const string Title = $"{Name} prices";   // constant strings only: still const

    public static readonly int RuntimeMajor = Environment.Version.Major;   // known at run time
    private static readonly string[] sizes = ["S", "M", "L"];              // arrays: never const

    public static string[] GetSizes() => [.. sizes];

    public static string Describe(int quantity)
    {
        switch (quantity)
        {
            case 0:
                return "nothing";
            case MaxQuantity:
                return "the maximum";
            default:
                return $"{quantity} pieces";
        }
    }

    public static string Price(int quantity, decimal discount = NoDiscount) =>
        $"{Title}: {quantity} x {UnitPrice} - {discount * 100:F0}% = {quantity * UnitPrice * (1 - discount):F2}";
}
