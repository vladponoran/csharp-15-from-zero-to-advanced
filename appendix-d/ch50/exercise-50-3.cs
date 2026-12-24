#:package Microsoft.Extensions.Configuration.Json@11.0.1
#:package Microsoft.Extensions.Configuration.EnvironmentVariables@11.0.1
#:package Microsoft.Extensions.Configuration.CommandLine@11.0.1
#:package Microsoft.Extensions.Configuration.Binder@11.0.1
// Exercise 50.3: the settings of a printer
using System.Text;
using Microsoft.Extensions.Configuration;

string json = """
    { "Printer": { "Name": "Hall", "Copies": 2, "Trays": [ "A4", "A5", "Labels" ], "Quiet": { "From": "20:00", "To": "08:00" } } }
    """;
Environment.SetEnvironmentVariable("EX503_Printer__Trays__1", "A3");               // only for this process
Environment.SetEnvironmentVariable("EX503_PRINTER__COPIES", "3");

Show();
Show("--Printer:Copies=0", "--Printer:Trays:0=B9", "--Printer:Quiet:To=20:00");
Show("--Printer:Color=true");

void Show(params string[] arguments)
{
    IConfiguration configuration = new ConfigurationBuilder()
        .AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(json)))
        .AddEnvironmentVariables("EX503_")
        .AddCommandLine(arguments)
        .Build();
    Console.WriteLine($"[{string.Join(' ', arguments)}]");
    try
    {
        PrinterSettings settings = configuration.GetSection("Printer").Get<PrinterSettings>(o => o.ErrorOnUnknownConfiguration = true) ?? new();
        string[] problems = [.. settings.Problems()];
        Console.WriteLine(problems is [] ? $"  {settings}" : string.Join('\n', problems.Select(problem => $"  wrong: {problem}")));
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"  wrong: {e.Message}");
    }
}

public sealed record PrinterSettings(string Name = "", int Copies = 1, string[]? Trays = null, QuietHours? Quiet = null)
{
    private static readonly string[] formats = ["A3", "A4", "A5", "Labels"];

    public IEnumerable<string> Problems()
    {
        if (Name.Trim() == "")
        {
            yield return "the name is missing";
        }
        if (Copies is < 1 or > 99)
        {
            yield return $"{Copies} copies are not possible";
        }
        foreach (string tray in (Trays ?? []).Except(formats))
        {
            yield return $"there is no paper {tray}";
        }
        if (Quiet is { } quiet && quiet.From == quiet.To)
        {
            yield return "the quiet hours begin and end at the same time";
        }
    }

    public override string ToString() => $"{Name}, {Copies} copies, trays {string.Join("/", Trays ?? [])}, quiet from {Quiet?.From:HH:mm} to {Quiet?.To:HH:mm}";
}

public sealed record QuietHours(TimeOnly From, TimeOnly To);                       // may go over midnight
