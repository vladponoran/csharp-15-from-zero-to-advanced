#:package Microsoft.Extensions.Configuration.Json@11.0.1
// Listing 50.22: a settings file becomes a list of keys and texts
using Microsoft.Extensions.Configuration;

IConfigurationRoot configuration = new ConfigurationBuilder()
    .SetBasePath(Path.GetFullPath("settings"))
    .AddJsonFile("appsettings.json")
    .Build();

foreach (var (key, value) in configuration.AsEnumerable().OrderBy(pair => pair.Key, StringComparer.Ordinal))
{
    Console.WriteLine($"{key,-18} {value ?? "(a section)"}");
}

IConfigurationSection desk = configuration.GetSection("Desk");
Console.WriteLine($"{desk["Name"]}, {desk["loandays"]} days");             // a key has no upper or lower case
Console.WriteLine($"missing value: {desk["Colour"] ?? "null"}, missing section: {configuration.GetSection("Shop").Exists()}");
