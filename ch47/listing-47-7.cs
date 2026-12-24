// Listing 47.7: everything that is in a class
using System.Reflection;

const BindingFlags Everything = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

foreach (MemberInfo member in typeof(Kettle).GetMembers(Everything).OrderBy(m => m.MemberType).ThenBy(m => m.Name, StringComparer.Ordinal))
{
    string note = member switch
    {
        MethodBase { IsSpecialName: true } => "special name",
        FieldInfo { IsPrivate: true } field when field.Name.Contains('<') => "written by the compiler",
        PropertyInfo property => $"get: {property.GetMethod?.Name}, set: {property.SetMethod?.Name ?? "none"}",
        EventInfo e => $"add: {e.AddMethod?.Name}, remove: {e.RemoveMethod?.Name}",
        _ => "",
    };
    Console.WriteLine($"{member.MemberType,-11} {member,-54} {note}".TrimEnd());
}

class Kettle(string owner)
{
    public const int Boiling = 100;
    private int degrees;

    public string Owner { get; } = owner;
    public int Degrees => degrees;
    public event EventHandler? Boiled;

    public void Heat(int by)
    {
        degrees = Math.Min(Boiling, degrees + by);
        if (degrees == Boiling)
        {
            Boiled?.Invoke(this, EventArgs.Empty);
        }
    }

    public static Kettle operator +(Kettle kettle, int by)
    {
        kettle.Heat(by);
        return kettle;
    }
}
