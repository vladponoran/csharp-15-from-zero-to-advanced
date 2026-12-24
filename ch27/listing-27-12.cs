// Listing 27.12: immutable collections make immutable types possible
using System.Collections.Immutable;

Console.WriteLine($"weekdays:   {string.Join(" ", Calendar.Weekdays)}");
// Calendar.Weekdays[0] = "Sunday";                        // error CS0200: the indexer is read-only
// Calendar.Weekdays = [];                                  // error CS0198: a static readonly field

int[] hours = [9, 13, 17];
var opening = new Opening("Main branch", hours);           // the constructor copies the array
hours[0] = 6;                                              // the caller changes its own array later
Console.WriteLine($"opening:    {opening}");

Opening longer = opening with { Hours = opening.Hours.Add(20) };   // a new value, the old one intact
Console.WriteLine($"longer:     {longer}");
Console.WriteLine($"original:   {opening}");

static class Calendar
{
    public static readonly ImmutableArray<string> Weekdays = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];
}

readonly record struct Opening(string Branch, ImmutableArray<int> Hours)
{
    public Opening(string branch, int[] hours) : this(branch, ImmutableArray.Create(hours)) { }

    public override string ToString() => $"{Branch}: {string.Join(", ", Hours)}";
}
