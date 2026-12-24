using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Library;

// How a command is written, and what it is for. It stands above the record of the command.
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class UsageAttribute(string form, string purpose) : Attribute
{
    public string Form { get; } = form;
    public string Purpose { get; } = purpose;
    public string Verb => Form.Split(' ')[0];
}

// The list of the commands, read from the commands themselves.
public static class Help
{
    // The compiler writes into a closed type which types are derived from it, in the order of their declaration.
    private static readonly ImmutableArray<Type> commands =
        [.. typeof(Command).GetCustomAttribute<IsClosedTypeAttribute>()!.DerivedTypes];

    private static readonly ImmutableArray<UsageAttribute> usages =
        [.. commands.Select(type => type.GetCustomAttribute<UsageAttribute>()).OfType<UsageAttribute>()];

    public static IEnumerable<string> Lines() => usages.Select(usage => $"{usage.Form,-31} {usage.Purpose}");

    public static string? FormOf(string verb) => usages.FirstOrDefault(usage => usage.Verb == verb)?.Form;

    // Commands about which the desk would say nothing.
    public static ImmutableArray<string> WithoutUsage { get; } =
        [.. commands.Where(type => !type.IsDefined(typeof(UsageAttribute), inherit: false)).Select(type => type.Name)];
}
