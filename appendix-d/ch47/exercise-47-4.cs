#!/usr/bin/env dotnet
// Exercise 47.4: the plug-ins, repaired
using System.Reflection;

var runner = new Runner();
runner.Add<Shouter>();
runner.Add<Counter>();
runner.Add<Broken>();
Console.WriteLine($"known: {string.Join(", ", runner.Names)}");
foreach ((string name, string? text) in new (string, string?)[]
    { ("shout", "Dune"), ("SHOUT", "Dune"), ("count", "Dune"), ("break", "Dune"), ("missing", "Dune"), ("shout", null) })
{
    try
    {
        Console.WriteLine($"{name}: {runner.Run(name, text!)}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"{name}: {e.GetType().Name}: {e.Message}");
    }
}

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
sealed class PluginAttribute(string name) : Attribute { public string Name { get; } = name; }

interface IPlugin { string Run(string text); }

[Plugin("shout")]
sealed class Shouter : IPlugin { public string Run(string text) => text.ToUpperInvariant(); }

[Plugin("count")]
sealed class Counter : IPlugin { public string Run(string text) => $"{text.Length} letters"; }

[Plugin("break")]
sealed class Broken : IPlugin { public string Run(string text) => throw new InvalidOperationException("nothing works today"); }

sealed class Runner
{
    private readonly Dictionary<string, IPlugin> plugins = new(StringComparer.OrdinalIgnoreCase);

    // The compiler checks the interface and the constructor. Only the name comes from the attribute
    public void Add<T>() where T : IPlugin, new()
    {
        string name = typeof(T).GetCustomAttribute<PluginAttribute>()?.Name
            ?? throw new InvalidOperationException($"{typeof(T).Name} has no [Plugin]");
        plugins.Add(name, new T());                            // throws for a name that is there already
    }

    public IEnumerable<string> Names => plugins.Keys.Order(StringComparer.Ordinal);

    // An ordinary call through the interface: no search, no Invoke, and exceptions arrive as they are
    public string Run(string name, string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return plugins.TryGetValue(name, out IPlugin? plugin)
            ? plugin.Run(text)
            : throw new KeyNotFoundException($"there is no plug-in '{name}'");
    }
}
