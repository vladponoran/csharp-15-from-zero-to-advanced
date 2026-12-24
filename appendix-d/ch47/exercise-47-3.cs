#!/usr/bin/env dotnet
// Exercise 47.3: options of a command line, described by attributes
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.WriteLine(CommandLine.Help<SearchOptions>());
Try("--author", "Austen", "--from", "1810", "--exact");
Try("--from", "1810");
Try("--author", "Austen", "--from", "long ago");
Try("--author", "--exact");
Try("--author", "Austen", "--colour", "red");

static void Try(params string[] args)
{
    Console.Write($"{string.Join(' ', args)}\n  ");
    try
    {
        Console.WriteLine(CommandLine.Read<SearchOptions>(args));
    }
    catch (FormatException e)
    {
        Console.WriteLine($"error: {e.Message}");
    }
}

record SearchOptions
{
    [Option("author", "the name of the author", Required = true)]
    public string Author { get; set; } = "";

    [Option("from", "the first year")]
    public int From { get; set; } = 1450;

    [Option("exact", "only the whole name")]
    public bool Exact { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
sealed class OptionAttribute(string name, string help) : Attribute
{
    public string Name { get; } = $"--{name}";
    public string Help { get; } = help;
    public bool Required { get; set; }
}

static class CommandLine
{
    private const DynamicallyAccessedMemberTypes Needed =
        DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor;

    public static string Help<[DynamicallyAccessedMembers(Needed)] T>() =>
        string.Join('\n', Options(typeof(T)).Select(o => $"{o.Option.Name,-9} {o.Option.Help}{(o.Option.Required ? " (required)" : "")}"));

    public static T Read<[DynamicallyAccessedMembers(Needed)] T>(string[] args) where T : new()
    {
        var result = new T();
        var options = Options(typeof(T)).ToDictionary(o => o.Option.Name);
        var given = new HashSet<string>();
        for (int i = 0; i < args.Length; i++)
        {
            if (!options.TryGetValue(args[i], out var found))
            {
                throw new FormatException($"{args[i]} is not known");
            }
            if (!given.Add(args[i]))
            {
                throw new FormatException($"{args[i]} is there twice");
            }
            if (found.Property.PropertyType == typeof(bool))   // its presence says everything
            {
                found.Property.SetValue(result, true);
                continue;
            }
            if (++i == args.Length || args[i].StartsWith("--", StringComparison.Ordinal))
            {
                throw new FormatException($"{found.Option.Name} needs a value");
            }
            found.Property.SetValue(result, Convert(args[i], found.Property.PropertyType, found.Option.Name));
        }
        return options.Keys.FirstOrDefault(name => options[name].Option.Required && !given.Contains(name)) is string missing
            ? throw new FormatException($"{missing} is missing") : result;
    }

    private static (PropertyInfo Property, OptionAttribute Option)[] Options([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type) =>
        [.. type.GetProperties().Where(p => p.IsDefined(typeof(OptionAttribute))).Select(p => (p, p.GetCustomAttribute<OptionAttribute>()!))];

    // A list of known types instead of a search for TryParse, so that nothing has to be found at run time
    private static object Convert(string text, Type type, string name) =>
        type == typeof(string) ? text
        : type == typeof(int) && int.TryParse(text, CultureInfo.InvariantCulture, out int number) ? number
        : type == typeof(DateOnly) && DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day) ? day
        : throw new FormatException($"'{text}' is not a value for {name}");
}
