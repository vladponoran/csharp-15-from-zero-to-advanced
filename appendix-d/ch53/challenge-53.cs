// Challenge 53: a time machine for a file of Lectern. It only reads
#:project ../../ch53/Lectern/src/Lectern.Core
#:project ../../ch53/Lectern/src/Lectern.Storage
using System.Globalization;
using Lectern;
using Lectern.Storage;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args is not [var path, .. { Length: 1 or 2 } days] || !days.All(day => DateOnly.TryParseExact(day, "yyyy-MM-dd", out _)))
{
    Console.WriteLine("usage: challenge-53 <file> <day> [<second day>], for example events.jsonl 2027-03-10");
    return 1;
}

if (Load(path) is not IReadOnlyList<Entry> history)
{
    return 2;
}
DateOnly[] stops = [.. days.Select(day => DateOnly.ParseExact(day, "yyyy-MM-dd")).Order()];
Library before = LibraryOn(stops[0]);
Console.WriteLine($"The library in the evening of {stops[0]:yyyy-MM-dd}: {before.Titles.Count} titles, {before.Members.Count} members, {before.Holds.Count} waiting");
foreach (Copy copy in before.Copies.Values.OrderBy(copy => copy.Id.Value))
{
    Console.WriteLine($"  {copy.Id} {before.Titles[copy.Ean].Name,-14} {Describe(copy.State, before)}");
}
if (stops is [_, var second])
{
    Library after = LibraryOn(second);
    Console.WriteLine($"What is different in the evening of {second:yyyy-MM-dd}:");
    foreach (Copy copy in after.Copies.Values.OrderBy(copy => copy.Id.Value).Where(copy => before.Copies.GetValueOrDefault(copy.Id)?.State != copy.State))
    {
        string old = before.Copies.GetValueOrDefault(copy.Id) is Copy known ? Describe(known.State, before) : "not there";
        Console.WriteLine($"  {copy.Id} {after.Titles[copy.Ean].Name,-14} {old} -> {Describe(copy.State, after)}");
    }
    foreach (Member member in after.Members.Values.OrderBy(member => member.Id.Value).Where(member => before.Members.GetValueOrDefault(member.Id)?.Owes != member.Owes))
    {
        Console.WriteLine($"  {member.Name} owes {member.Owes}");
    }
}
return 0;

Library LibraryOn(DateOnly day) => Replay(history.TakeWhile(entry => DateOnly.FromDateTime(entry.At.LocalDateTime) <= day));

static Library Replay(IEnumerable<Entry> entries) => entries.Aggregate(Library.Empty, (library, entry) => library.Apply(entry.Events));

static string Describe(CopyState state, Library library) => state switch
{
    OnShelf => "on the shelf",
    OnLoan(var by, var due, _) => $"{library.Members[by].Name} until {due:MM-dd}",
    SetAside(var reader, var until) => $"waits for {library.Members[reader].Name} until {until:MM-dd}",
    Withdrawn(var reason) => $"withdrawn, {reason}",
};

// EventFile opens a file for writing and cuts off half a line. So it gets a copy, and the original stays as it is, even while Lectern is running.
static IReadOnlyList<Entry>? Load(string path)
{
    string copy = Path.Combine(AppContext.BaseDirectory, $"time-machine-{Guid.NewGuid():N}.jsonl");
    try
    {
        using (var source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (FileStream target = File.Create(copy))
        {
            source.CopyTo(target);
        }
        Result<EventFile> opened = EventFile.Open(copy);
        if (opened is not EventFile file)
        {
            Console.WriteLine(((Problem)opened.Value!).Message);
            return null;
        }
        using (file)
        {
            _ = Replay(file.Entries);                                           // do all the entries fit together?
            return file.Entries;
        }
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException or KeyNotFoundException or ArgumentException or InvalidOperationException)
    {
        Console.WriteLine($"the file cannot be used: {e.Message}");
        return null;
    }
    finally
    {
        File.Delete(copy);
    }
}
