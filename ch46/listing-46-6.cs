// Listing 46.6: notes about objects that belong to somebody else
using System.Runtime.CompilerServices;

var inDictionary = new Dictionary<Reader, List<string>>();
var inTable = new ConditionalWeakTable<Reader, List<string>>();

var ana = new Reader("Ana");
inTable.GetOrAdd(ana, _ => []).Add("prefers large print");
inTable.GetOrAdd(ana, _ => []).Add("comes on Mondays");
Console.WriteLine($"Ana: {string.Join(", ", inTable.TryGetValue(ana, out var notes) ? notes : [])}");
Console.WriteLine($"another Ana: {(inTable.TryGetValue(new Reader("Ana"), out _) ? "has notes" : "no notes")}");

WeakReference first = Visit("Ion", reader => inDictionary.Add(reader, ["asked for Dune"]));
WeakReference second = Visit("Mara", reader => inTable.Add(reader, ["asked for Emma"]));
GC.Collect();                                                  // only for the demonstration
Console.WriteLine($"Ion, with a note in the dictionary: {(first.IsAlive ? "still in memory" : "gone")}, {inDictionary.Count} entry");
Console.WriteLine($"Mara, with a note in the table:     {(second.IsAlive ? "still in memory" : "gone")}, {inTable.Count()} entry, Ana's");
GC.KeepAlive(ana);

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Visit(string name, Action<Reader> takeNote)
{
    var reader = new Reader(name);
    takeNote(reader);
    return new WeakReference(reader);                          // nobody here keeps the reader any longer
}

sealed record Reader(string Name);
