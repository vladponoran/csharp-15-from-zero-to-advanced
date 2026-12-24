using System.Collections.Immutable;
using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Lectern.App;

// The section "Service" as it is written.
public sealed record ServiceText(string Address = "https://openlibrary.org/", double SecondsBetween = 1, int Workers = 4);

public sealed record WrongSettings(ImmutableArray<Problem> Problems);

public union SettingsResult(Settings, WrongSettings);

// Settings that have been checked. There is only one way to get them, and it is Read.
public sealed class Settings
{
    // What a value has to be, in words and as a check
    private sealed record Form(string Words, Func<string, bool> Fits);

    private static readonly Form days = Whole(1, 365), count = Whole(0, 1000);
    private static readonly Form amount = new("an amount from 0 to 10000 with at most two decimals", IsAmount);

    // Every setting that exists. What is not in this table, or in the two lines below it, is a mistake.
    private static readonly Dictionary<string, Form> forms = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Folder"] = new("the name of a folder", text => !string.IsNullOrWhiteSpace(text)),
        ["Policy:BookDays"] = days,
        ["Policy:AudioBookDays"] = days,
        ["Policy:GameDays"] = days,
        ["Policy:PickupDays"] = days,
        ["Policy:AdultLimit"] = count,
        ["Policy:ChildLimit"] = count,
        ["Policy:Renewals"] = count,
        ["Policy:FeePerDay"] = amount,
        ["Policy:LargestFee"] = amount,
        ["Policy:DebtLimit"] = amount,
        ["Service:Address"] = new("an address that begins with https://", IsAddress),
        ["Service:SecondsBetween"] = new("a number from 0 to 60", IsPause),
        ["Service:Workers"] = Whole(1, 16),
    };
    private static readonly string[] groups = ["Policy", "Service", "Logging", "Logging:LogLevel"];
    private static readonly Form level = new("a level of the log", text => Enum.GetNames<LogLevel>().Contains(text, StringComparer.OrdinalIgnoreCase));

    private Settings(string folder, Policy policy, Uri address, TimeSpan distance, int workers) =>
        (Folder, Policy, Address, Distance, Workers) = (folder, policy, address, distance, workers);

    public string Folder { get; }
    public Policy Policy { get; }
    public Uri Address { get; }
    public TimeSpan Distance { get; }
    public int Workers { get; }

    // Either settings, or all the problems at once.
    public static SettingsResult Read(IConfiguration configuration)
    {
        ImmutableArray<Problem> problems =
        [
            .. from setting in configuration.AsEnumerable()
               orderby setting.Key
               let problem = Check(setting.Key, setting.Value)
               where problem is not null
               select new Problem($"{setting.Key}: {problem}"),
        ];
        if (problems is not [])
        {
            return new WrongSettings(problems);
        }
        // Every text fits, so nothing can go wrong from here on. What is not written gets its default.
        Policy policy = configuration.GetSection("Policy").Get<Policy>() ?? new Policy();
        ServiceText service = configuration.GetSection("Service").Get<ServiceText>() ?? new ServiceText();
        return new Settings(configuration["Folder"] ?? "lectern-data", policy,
            new Uri(service.Address.TrimEnd('/') + "/"), TimeSpan.FromSeconds(service.SecondsBetween), service.Workers);
    }

    // What is wrong with this setting, or null
    private static string? Check(string name, string? text)
    {
        if (groups.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            return text is null ? null : $"'{text}' stands where a group of settings belongs";
        }
        Form? form = name.StartsWith("Logging:LogLevel:", StringComparison.OrdinalIgnoreCase) ? level : forms.GetValueOrDefault(name);
        return (form, text) switch
        {
            (null, _) => "there is no such setting",
            (_, null) => "the value is missing",
            _ => form.Fits(text) ? null : $"'{text}' is not {form.Words}",
        };
    }

    private static Form Whole(int from, int to) => new(
        $"a whole number from {from} to {to}",
        text => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) && value >= from && value <= to);

    // The same rule as in Money. Otherwise, a fee of 0.125 would be noticed only when the first reader is late.
    private static bool IsAmount(string text) =>
        decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal value)
        && value is >= 0 and <= 10_000 && value == decimal.Round(value, 2);

    private static bool IsPause(string text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value is >= 0 and <= 60;

    // Without encryption only on our own computer
    private static bool IsAddress(string text) =>
        Uri.TryCreate(text, UriKind.Absolute, out Uri? address)
        && (address.Scheme == Uri.UriSchemeHttps || (address.Scheme == Uri.UriSchemeHttp && address.IsLoopback));
}
