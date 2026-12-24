// Listing 19.28: working with the individual flags of a value
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Toppings order = Toppings.Cheese | Toppings.Olives | Toppings.Basil;

Console.Write("set flags:");
foreach (Toppings t in Enum.GetValues<Toppings>())
{
    if (t != Toppings.None && int.IsPow2((int)t) && order.HasFlag(t))
    {
        Console.Write($" {t}");
    }
}
Console.WriteLine();
Console.WriteLine($"count: {int.PopCount((int)order)}, price: {Price(order):0.00}");

Toppings fromUser = (Toppings)0b1000_0011;
Console.WriteLine($"{fromUser}: valid {IsValid(fromUser)}");
Console.WriteLine($"{order}: valid {IsValid(order)}");
Console.WriteLine($"size of Toppings: {sizeof(Toppings)} byte");

static bool IsValid(Toppings value) => (value & ~Toppings.Everything) == 0;

static decimal Price(Toppings toppings)
{
    decimal price = 8.00m;
    for (int bit = 0; bit < 8; bit++)
    {
        Toppings single = (Toppings)(1 << bit);
        if ((toppings & single) != 0)
        {
            price += single == Toppings.Cheese ? 1.50m : 0.75m;
        }
    }
    return price;
}

[Flags]
enum Toppings : byte
{
    None = 0,
    Cheese = 1 << 0,
    Ham = 1 << 1,
    Mushrooms = 1 << 2,
    Olives = 1 << 3,
    Basil = 1 << 4,
    Everything = Cheese | Ham | Mushrooms | Olives | Basil
}
