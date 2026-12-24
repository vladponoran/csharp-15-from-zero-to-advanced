#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.27: rules for data, as generic attributes
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
object[] things = [new Book("Dune", 1965, 9.5), new Book("", 3015, -1), new Reader("ana", new DateOnly(2027, 3, 26))];
foreach (object thing in things)
{
    string[] problems = [.. Rules.Check(thing)];
    Console.WriteLine($"{thing}: {(problems.Length == 0 ? "fine" : "")}");
    foreach (string problem in problems)
    {
        Console.WriteLine($"  {problem}");
    }
}

record Book(
    [property: Text(1, 100)] string Title,
    [property: Between<int>(1450, 2100)] int Year,
    [property: Between<double>(0, 1_000)] double Price);

record Reader([property: Text(2, 50), OneOf<string>("Ana", "Ion", "Mara")] string Name, DateOnly Since);

abstract class RuleAttribute : Attribute
{
    public abstract string? Check(object? value);              // null: nothing to complain about
}

[AttributeUsage(AttributeTargets.Property)]
sealed class TextAttribute(int shortest, int longest) : RuleAttribute
{
    public override string? Check(object? value) =>
        value is string text && text.Length >= shortest && text.Length <= longest ? null : $"needs {shortest} to {longest} characters";
}

[AttributeUsage(AttributeTargets.Property)]
sealed class BetweenAttribute<T>(T min, T max) : RuleAttribute where T : IComparable<T>
{
    public override string? Check(object? value) =>
        value is T number && number.CompareTo(min) >= 0 && number.CompareTo(max) <= 0 ? null : $"{value} is not between {min} and {max}";
}

[AttributeUsage(AttributeTargets.Property)]
sealed class OneOfAttribute<T>(params T[] allowed) : RuleAttribute
{
    public override string? Check(object? value) =>
        value is T item && allowed.Contains(item) ? null : $"{value} is not one of {string.Join(", ", allowed)}";
}

static class Rules
{
    public static IEnumerable<string> Check(object thing) =>
        from property in thing.GetType().GetProperties()
        from rule in property.GetCustomAttributes<RuleAttribute>()                // finds the derived ones, too
        let problem = rule.Check(property.GetValue(thing))
        where problem is not null
        select $"{property.Name}: {problem}";
}
