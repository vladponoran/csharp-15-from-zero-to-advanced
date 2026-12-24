// Exercise 34.2: the shipping cost of exercise 7.5, with a tuple and positional patterns
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// (a) The same six orders as exercise 7.5, with the same answers
(string Destination, double Weight, decimal Total)[] orders =
    [("RO", 1.5, 100m), ("RO", 3, 100m), ("RO", 3, 350m), ("EU", 1, 350m), ("EU", 5, 50m), ("US", 1, 500m)];
foreach (var (destination, weight, total) in orders)
{
    Console.WriteLine($"{destination} {weight,3} kg {total,4}: string key {ShippingByKey(destination, weight, total),3}, " +
                      $"tuple {Shipping(destination, weight, total),3}");
}

// (b) The extended rules: express delivery, a free threshold for the EU, and invalid weights
(string, double, decimal, bool)[] more =
    [("RO", 1, 50m, true), ("EU", 1, 600m, false), ("EU", 25, 600m, false), ("RO", 0, 10m, false), ("RO", double.NaN, 10m, false)];
foreach (var (destination, weight, total, express) in more)
{
    try
    {
        Console.WriteLine($"{destination} {weight,3} kg {total,4} {(express ? "express" : "normal "),-7}: {Shipping2(destination, weight, total, express)}");
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine($"{destination} {weight,3} kg: {e.Message}");
    }
}

static int ShippingByKey(string destination, double weight, decimal orderTotal) =>
    $"{destination}-{(weight > 2 ? "heavy" : "light")}" switch
    {
        _ when destination == "RO" && orderTotal > 300 => 0,
        "RO-light" => 15,
        "RO-heavy" => 25,
        "EU-light" => 40,
        "EU-heavy" => 70,
        _ => 120
    };

static int Shipping(string destination, double weight, decimal orderTotal) => (destination, weight, orderTotal) switch
{
    ("RO", _, > 300m) => 0,
    ("RO", <= 2, _) => 15,
    ("RO", _, _) => 25,
    ("EU", <= 2, _) => 40,
    ("EU", _, _) => 70,
    _ => 120,
};

static int Shipping2(string destination, double weight, decimal orderTotal, bool express) =>
    (destination, weight, orderTotal, express) switch
    {
        (_, double.NaN or <= 0, _, _) => throw new ArgumentOutOfRangeException(nameof(weight), "the weight must be positive"),
        (_, > 20, _, _) => throw new ArgumentOutOfRangeException(nameof(weight), "parcels over 20 kg go by freight"),
        ("RO", _, _, true) => 35,
        ("RO", _, > 300m, false) or ("EU", <= 2, > 500m, false) => 0,
        ("RO", <= 2, _, _) => 15,
        ("RO", _, _, _) => 25,
        ("EU", <= 2, _, _) => 40,
        ("EU", _, _, _) => 70,
        _ => 120,
    };
