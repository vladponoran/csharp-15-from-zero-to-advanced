// Listing 35.15: an if chain that becomes a table, and one that should stay an if chain
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

(Customer, decimal)[] orders =
[
    (new Customer("Ana", Years: 6, IsStudent: false, Country: "RO"), 250m),
    (new Customer("Ion", Years: 1, IsStudent: true, Country: "RO"), 40m),
    (new Customer("Eva", Years: 0, IsStudent: false, Country: "DE"), 600m),
    (new Customer("Dan", Years: 2, IsStudent: false, Country: "RO"), 90m),
];
foreach (var (customer, total) in orders)
{
    Console.WriteLine($"{customer.Name}: nested ifs {DiscountWithIf(customer, total):P0}, switch {Discount(customer, total):P0}");
}

string[] inputs = ["2027-03-01", "01.03.2027", "March 1, 2027", "soon"];
foreach (string input in inputs)
{
    Console.WriteLine($"{input,-14} -> {ParseDate(input)}");
}

// Before: nested conditions, where the rules hide in the structure of the code
static decimal DiscountWithIf(Customer customer, decimal total)
{
    if (customer.Country == "RO")
    {
        if (customer.IsStudent)
        {
            return 0.15m;
        }
        if (customer.Years >= 5)
        {
            return total > 200 ? 0.12m : 0.10m;
        }
    }
    else if (total > 500)
    {
        return 0.05m;
    }
    return 0m;
}

// After: one line per rule, in the order in which the rules apply
static decimal Discount(Customer customer, decimal total) => (customer, total) switch
{
    ({ Country: "RO", IsStudent: true }, _) => 0.15m,
    ({ Country: "RO", Years: >= 5 }, > 200) => 0.12m,
    ({ Country: "RO", Years: >= 5 }, _) => 0.10m,
    ({ Country: not "RO" }, > 500) => 0.05m,
    _ => 0m,
};

// A sequence of attempts with side effects: here the if chain is the clearer form
static string ParseDate(string text)
{
    if (DateOnly.TryParseExact(text, "yyyy-MM-dd", out DateOnly date))
    {
        return $"{date:yyyy-MM-dd} (ISO)";
    }
    if (DateOnly.TryParseExact(text, "dd.MM.yyyy", out date))
    {
        return $"{date:yyyy-MM-dd} (with dots)";
    }
    if (DateOnly.TryParse(text, out date))
    {
        return $"{date:yyyy-MM-dd} (free form)";
    }
    return "not a date";
}

record Customer(string Name, int Years, bool IsStudent, string Country);
