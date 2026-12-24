// Listing 23.11: extension methods for enums, interfaces and arrays
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// An enum cannot declare methods (section 19.4), but it can have extension methods
Weekday day = Weekday.Friday;
Console.WriteLine($"{day}: weekend? {day.IsWeekend()}, next: {day.Next()}, after that: {day.Next().Next()}");
Console.WriteLine($"{Weekday.Sunday}: next: {Weekday.Sunday.Next()}");

// An extension method of an interface works for every type that implements it
IPriced[] basket = [new Book("Dune", 12.40m), new Ticket("Concert", 30m)];
foreach (IPriced item in basket)
{
    Console.WriteLine($"{item.Name,-8} {item.Price,6:F2} with tax {item.PriceWithTax(0.19m),6:F2}");
}

// Arrays are types too
double[] temperatures = [21.5, 19.0, 23.25];
Console.WriteLine($"mean {temperatures.Mean():F2}, spread {temperatures.Spread():F2}");

enum Weekday { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

interface IPriced
{
    string Name { get; }
    decimal Price { get; }
}

record class Book(string Name, decimal Price) : IPriced;
record class Ticket(string Name, decimal Price) : IPriced;

static class WeekdayExtensions
{
    public static bool IsWeekend(this Weekday day) => day is Weekday.Saturday or Weekday.Sunday;
    public static Weekday Next(this Weekday day) => day == Weekday.Sunday ? Weekday.Monday : day + 1;
}

static class PricedExtensions
{
    public static decimal PriceWithTax(this IPriced item, decimal rate) =>
        Math.Round(item.Price * (1 + rate), 2);
}

static class ArrayExtensions
{
    public static double Mean(this double[] values)
    {
        double sum = 0;
        foreach (double value in values) sum += value;
        return sum / values.Length;
    }

    public static double Spread(this double[] values)
    {
        double min = values[0], max = values[0];
        foreach (double value in values)
        {
            if (value < min) min = value;
            if (value > max) max = value;
        }
        return max - min;
    }
}
