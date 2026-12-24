// Exercise 34.3: validating orders with property patterns and extended property patterns
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var ana = new Customer("Ana", "ana@example.com", Verified: true);
var ion = new Customer("Ion", null, Verified: false);
var cluj = new Address("RO", "Cluj", "400001");
Order[] orders =
[
    new(1, ana, cluj, [new("Dune", 1, 45m)]),
    new(2, ana, cluj, []),
    new(3, ion, cluj, [new("Emma", 1, 30m)]),
    new(4, ana with { Email = "" }, cluj, [new("Emma", 1, 30m)]),
    new(5, ana, cluj with { Postcode = "4001" }, [new("Emma", 1, 30m)]),
    new(6, ana, null, [new("Emma", 1, 30m)]),
    new(7, ana with { Verified = false }, new("DE", "Berlin", "10115"), [new("Atlas", 2, 6000m)]),
    new(8, ana, cluj, [new("Emma", 0, 30m)]),
    new(9, ana, new("FR", "Paris", "75001"), [new("Dune", 1, 45m), new("Emma", 2, 30m)]),
];
foreach (Order order in orders)
{
    Console.WriteLine($"order {order.Id}: {Problem(order) ?? $"valid, total {order.Total:0.00}"}");
}

// The first problem found, or null; the arms are ordered from the most basic check to the most specific
static string? Problem(Order order) => order switch
{
    { Lines.Count: 0 } => "no lines",
    { Customer.Email: null or "" } => $"no e-mail address for {order.Customer.Name}",
    { ShipTo: null } => "no delivery address",
    { ShipTo: { Country: "RO", Postcode.Length: not 6 } } => $"a Romanian postcode has six digits, not '{order.ShipTo.Postcode}'",
    { Total: > 5000m, Customer.Verified: false } => $"{order.Total:0.00} needs a verified customer",
    _ when order.Lines.Any(l => l is { Quantity: <= 0 }) => "a line with no quantity",
    _ => null,
};

record Customer(string Name, string? Email, bool Verified);
record Address(string Country, string City, string Postcode);
record Line(string Title, int Quantity, decimal Price);
record Order(int Id, Customer Customer, Address? ShipTo, List<Line> Lines)
{
    public decimal Total => Lines.Sum(l => l.Quantity * l.Price);
}
