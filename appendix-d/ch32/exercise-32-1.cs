// Exercise 32.1: element and aggregation operators on a list of orders
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Order[] orders =
[
    new(1, "Ana", 3, 12.50m),
    new(2, "Ion", 1, 149.00m),
    new(3, "Maria", 10, 4.20m),
    new(4, "Ana", 2, 75.00m),
    new(5, "Dan", 1, 9.99m),
    new(6, "Maria", 4, 31.25m),
];

// (a) Elements
Console.WriteLine($"first over 100:   {orders.First(o => o.Total > 100m)}");
Console.WriteLine($"last of Maria:    {orders.Last(o => o.Customer == "Maria")}");
Console.WriteLine($"Dan's only order: {orders.Single(o => o.Customer == "Dan")}");
Console.WriteLine($"Elena's order:    {orders.SingleOrDefault(o => o.Customer == "Elena")?.ToString() ?? "none"}");
try
{
    Console.WriteLine(orders.Single(o => o.Customer == "Ana"));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Ana's only order: {e.Message}");
}

// (b) Aggregates with the dedicated operators: four passes over the orders
decimal revenue = orders.Sum(o => o.Total);
decimal average = orders.Average(o => o.Total);
Order cheapest = orders.MinBy(o => o.Total)!;
Order dearest = orders.MaxBy(o => o.Total)!;
Console.WriteLine($"revenue {revenue}, average {average:0.00}, cheapest #{cheapest.Number}, dearest #{dearest.Number}");

// (c) The same in one pass with Aggregate; the seed is a tuple, the result selector computes the average
var summary = orders.Aggregate(
    (Count: 0, Sum: 0m, Min: (Order?)null, Max: (Order?)null),
    (s, o) => (s.Count + 1,
               s.Sum + o.Total,
               s.Min is null || o.Total < s.Min.Total ? o : s.Min,
               s.Max is null || o.Total > s.Max.Total ? o : s.Max),
    s => (s.Sum, Average: s.Count == 0 ? 0m : s.Sum / s.Count, s.Min, s.Max));
Console.WriteLine($"one pass: revenue {summary.Sum}, average {summary.Average:0.00}, cheapest #{summary.Min?.Number}, dearest #{summary.Max?.Number}");
Console.WriteLine($"same answers: {summary.Sum == revenue && summary.Average == average && summary.Min == cheapest && summary.Max == dearest}");

// (d) The same questions about no orders
Order[] none = [];
Console.WriteLine($"no orders: Sum {none.Sum(o => o.Total)}, MinBy {none.MinBy(o => o.Total)?.ToString() ?? "null"}, FirstOrDefault {none.FirstOrDefault()?.ToString() ?? "null"}");
try
{
    Console.WriteLine(none.Average(o => o.Total));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"no orders: Average throws: {e.Message}");
}
Console.WriteLine($"no orders: Average of nullable {none.Average(o => (decimal?)o.Total)?.ToString() ?? "null"}");

record Order(int Number, string Customer, int Quantity, decimal UnitPrice)
{
    public decimal Total => Quantity * UnitPrice;
    public override string ToString() => $"#{Number} {Customer} {Total:0.00}";
}
