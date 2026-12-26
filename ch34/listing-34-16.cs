// Listing 34.16: the switch expression: arms, guards, types of the result, throw and nesting
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Every kind of pattern can be an arm; a when clause adds a condition on the variables of the pattern
static string Review(Order order) => order switch
{
    { Lines: 0 } => "empty order",
    { Total: > 1000m, Customer.Vip: false } => "needs approval",
    { Customer: { Vip: true } c } when c.Since.Year < 2020 => $"ship first: loyal VIP {c.Name}",
    { Customer.Vip: true } => "ship first",
    { Express: true, Total: var t } when t < 20m => "express on a small order: add a fee",
    _ => "normal",
};
var ana = new Customer("Ana", true, new DateOnly(2018, 3, 1));
var ion = new Customer("Ion", false, new DateOnly(2024, 6, 1));
var dan = new Customer("Dan", true, new DateOnly(2023, 1, 9));
Order[] orders = [new(ion, 0, 0m, false), new(ion, 3, 1500m, false), new(ana, 2, 80m, false), new(dan, 1, 15m, true),
                  new(ion, 1, 15m, true), new(ion, 4, 120m, false)];
foreach (Order order in orders)
{
    Console.WriteLine($"{order.Customer.Name}, {order.Lines} lines, {order.Total,7:0.00}: {Review(order)}");
}

// The type of the result: the best common type of the arms, or the type the context asks for
int code = 2;
var natural = code switch { 1 => 1.5, _ => 2 };                     // int converts to double: double
int? targeted = code switch { 1 => 10, _ => null };                 // no natural type, but int? is asked for
IEnumerable<int> numbers = code switch { 1 => new List<int> { 1 }, _ => new[] { 2, 2 } };
Console.WriteLine($"{natural} ({natural.GetType().Name}), {targeted?.ToString() ?? "null"}, {numbers.GetType().Name}");

// throw is allowed as an arm: the arm has no value, so it does not take part in the type
static int Parse(string text) => text switch
{
    null or "" => throw new ArgumentException("nothing to parse", nameof(text)),
    _ when int.TryParse(text, CultureInfo.InvariantCulture, out int value) => value,
    _ => throw new FormatException($"'{text}' is not a number"),
};
foreach (string text in (string[])["42", "", "forty-two"])
{
    try
    {
        Console.WriteLine($"parsed {Parse(text)}");
    }
    catch (Exception e) when (e is ArgumentException or FormatException)
    {
        Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    }
}

// A switch expression is an expression: it can be nested, and it can appear wherever a value can
static string Season(int month, int day) => month switch
{
    12 or 1 or 2 => "winter",
    3 => day < 21 ? "winter" : "spring",
    4 or 5 => "spring",
    6 => day switch { < 21 => "spring", _ => "summer" },
    7 or 8 => "summer",
    9 => day switch { < 23 => "summer", _ => "autumn" },
    10 or 11 => "autumn",
    _ => throw new ArgumentOutOfRangeException(nameof(month)),
};
Console.WriteLine($"{Season(3, 10)}, {Season(6, 21)}, {Season(9, 22)}, {Season(11, 2)}");

record Customer(string Name, bool Vip, DateOnly Since);
record Order(Customer Customer, int Lines, decimal Total, bool Express);
