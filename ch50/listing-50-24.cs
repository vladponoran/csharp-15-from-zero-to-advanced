#:package Microsoft.Extensions.Configuration.Binder@11.0.1
// Listing 50.24: from texts to a typed object, and what is not noticed
using System.Globalization;
using Microsoft.Extensions.Configuration;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Show("a good section", ("LoanDays", "14"), ("FinePerDay", "0.50"), ("Opens", "09:30"), ("Phones:0", "10"), ("Phones:1", "11"));
Show("one value", ("loandays", "14"));
Show("no section");
Show("a misspelled key", ("LoanDay", "14"));
Show("an impossible value", ("LoanDays", "-3"));
Show("not a number", ("LoanDays", "two weeks"));
Show("a comma", ("FinePerDay", "0,50"));

void Show(string title, params (string Key, string Value)[] settings)
{
    IConfiguration configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(settings.Select(s => KeyValuePair.Create($"Desk:{s.Key}", (string?)s.Value)))
        .Build();
    Console.WriteLine($"{title}:");
    foreach (bool strict in (bool[])[false, true])
    {
        string result;
        try
        {
            result = configuration.GetSection("Desk").Get<DeskSettings>(options => options.ErrorOnUnknownConfiguration = strict)?.ToString() ?? "null";
        }
        catch (InvalidOperationException e)
        {
            result = $"{e.GetType().Name}: {e.Message}";
        }
        Console.WriteLine($"  {(strict ? "strict" : "normal")}  {result}");
    }
}

public sealed record DeskSettings(int LoanDays = 21, decimal FinePerDay = 0.25m, TimeOnly Opens = default, string[]? Phones = null)
{
    public override string ToString() => $"{LoanDays} days, {FinePerDay} per day, opens at {Opens:HH:mm}, phones: {string.Join(" ", Phones ?? ["none"])}";
}
