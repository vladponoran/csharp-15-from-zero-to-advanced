using System.Collections.Immutable;
using Microsoft.Extensions.Configuration;

namespace Library.Tests;

public class SettingsTests
{
    private static Settings? Read(out ImmutableArray<Problem> problems, params (string Key, string Value)[] changes) =>
        Settings.Read(new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")                                  // the file that is delivered with the program
            .AddInMemoryCollection(changes.Select(change => KeyValuePair.Create($"Library:{change.Key}", (string?)change.Value)))
            .Build().GetSection("Library"), out problems);

    [Fact]
    public void The_delivered_file_is_right()
    {
        Settings settings = Assert.IsType<Settings>(Read(out ImmutableArray<Problem> problems));

        Assert.Empty(problems);
        Assert.False(settings.Practice);
        Assert.Equal([0m, 0.25m, 10m], ((int[])[2, 3, 100]).Select(days => settings.Fines(days).Amount));
        Assert.False(settings.Hours.IsOpen(new DateOnly(2027, 3, 8)));         // a Monday, but a holiday
    }

    [Fact]
    public void Practising_never_touches_the_real_folder()
    {
        Settings real = Read(out _)!, practice = Read(out _, ("Practice", "true"))!;
        Assert.Equal(Path.Combine(real.Folder, "practice"), practice.Folder);
    }

    [Theory]
    [InlineData("Folder", " ", "Folder: the name is missing")]
    [InlineData("TimeZone", "Mars", "TimeZone: 'Mars' is unknown")]
    [InlineData("Fines:PerDay", "-1", "Fines: no value may be negative")]
    [InlineData("OpeningHours:Sunday", "18:00-09:00", "OpeningHours: 'Sunday: 18:00-09:00' is not a day with its hours")]
    [InlineData("ClosedOn:1", "2027-02-29", "ClosedOn: '2027-02-29' is not a date")]
    public void A_wrong_value_is_named(string key, string value, string expected)
    {
        Assert.Null(Read(out ImmutableArray<Problem> problems, (key, value)));
        Assert.Equal([new Problem(expected)], problems);
    }

    [Fact]
    public void Several_wrong_values_are_reported_together()
    {
        Read(out ImmutableArray<Problem> problems, ("Folder", ""), ("TimeZone", "Mars"));
        Assert.Equal(2, problems.Length);
    }

    [Fact]
    public void A_misspelled_key_is_noticed()
    {
        Read(out ImmutableArray<Problem> problems, ("Practise", "true"));
        Assert.Contains("'Practise'", Assert.Single(problems).Message);
    }
}
