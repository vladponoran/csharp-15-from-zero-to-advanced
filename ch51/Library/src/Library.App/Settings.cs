using System.Collections.Immutable;
using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace Library;

// The section "Library" as it is written. Every value has a default or may be missing.
public sealed record SettingsText(
    string Folder = "library-data", string TimeZone = "UTC", bool Practice = false,
    FineText? Fines = null, Dictionary<string, string>? OpeningHours = null, string[]? ClosedOn = null);

public sealed record FineText(decimal PerDay = 0m, int GraceDays = 0, decimal Maximum = decimal.MaxValue);

// The same as objects that the library can use. Whoever has one of these does not need to check anything any more.
public sealed class Settings
{
    // private: only the method Read can create settings
    private Settings(string folder, bool practice, TimeZoneInfo zone, Func<int, Money> fines, OpeningHours hours) =>
        (Folder, Practice, Zone, Fines, Hours) = (folder, practice, zone, fines, hours);

    public string Folder { get; }
    public bool Practice { get; }
    public TimeZoneInfo Zone { get; }
    public Func<int, Money> Fines { get; }
    public OpeningHours Hours { get; }

    // Either settings, or null and all the problems at once.
    public static Settings? Read(IConfiguration section, out ImmutableArray<Problem> problems)
    {
        SettingsText text;
        try
        {
            text = section.Get<SettingsText>(options => options.ErrorOnUnknownConfiguration = true) ?? new();
        }
        catch (InvalidOperationException e)                                   // a misspelled key, or a text that is not a number
        {
            problems = [new Problem(e.Message)];
            return null;
        }

        var found = ImmutableArray.CreateBuilder<Problem>();
        if (string.IsNullOrWhiteSpace(text.Folder))
        {
            found.Add(new Problem("Folder: the name is missing"));
        }
        if (!TimeZoneInfo.TryFindSystemTimeZoneById(text.TimeZone, out TimeZoneInfo? zone))
        {
            found.Add(new Problem($"TimeZone: '{text.TimeZone}' is unknown"));
        }
        FineText fines = text.Fines ?? new();
        if (fines is not { PerDay: >= 0m, GraceDays: >= 0, Maximum: >= 0m })
        {
            found.Add(new Problem("Fines: no value may be negative"));
        }

        var week = new Dictionary<DayOfWeek, (TimeOnly, TimeOnly)>();
        foreach (var (name, hours) in text.OpeningHours ?? [])
        {
            if (Enum.TryParse(name, ignoreCase: true, out DayOfWeek weekday) && hours.Split('-') is [var from, var to]
                && TimeOnly.TryParseExact(from, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly opens)
                && TimeOnly.TryParseExact(to, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly closes) && opens < closes)
            {
                week[weekday] = (opens, closes);
            }
            else
            {
                found.Add(new Problem($"OpeningHours: '{name}: {hours}' is not a day with its hours"));
            }
        }
        if (week.Count == 0)
        {
            found.Add(new Problem("OpeningHours: the library is never open"));
        }
        var closed = new List<DateOnly>();
        foreach (string day in text.ClosedOn ?? [])
        {
            if (DateOnly.TryParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
            {
                closed.Add(date);
            }
            else
            {
                found.Add(new Problem($"ClosedOn: '{day}' is not a date"));
            }
        }

        string folder = text.Practice ? Path.Combine(text.Folder, "practice") : text.Folder;      // practising never touches the real data
        problems = found.ToImmutable();
        return problems is []
            ? new Settings(folder, text.Practice, zone!, Library.Fines.PerDay(fines.PerDay).AfterGrace(fines.GraceDays).CappedAt(fines.Maximum),
                new OpeningHours(week, closed))
            : null;
    }
}
