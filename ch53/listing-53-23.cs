// Listing 53.23: what is in the file, and what happens when it is damaged
#:project Lectern/src/Lectern.Core
#:project Lectern/src/Lectern.Storage
using Lectern;
using Lectern.Storage;

const string folder = "listing-53-23-files";                                   // created here, and deleted at the end
Directory.CreateDirectory(folder);
string path = Path.Combine(folder, "events.jsonl");
Ean dune = (Ean)Ean.Parse("978-0441013593").Value!;

using (EventFile file = (EventFile)EventFile.Open(path).Value!)
{
    Work(file, new AddTitle(new Book(dune, "Dune", 1965, "Frank Herbert", 412)), new AddCopy(dune), new Join("Mia Șerban", MemberKind.Child),
        new Join("Ana Radu", MemberKind.Adult), new Lend(new CopyId(1), new MemberId(2)), new Reserve(dune, new MemberId(1)), new Return(new CopyId(1)));
}
Console.WriteLine(File.ReadAllText(path));

string whole = File.ReadAllText(path);
Try("half a line at the end", whole + """{"at":"2027-03-01T09:00:00+00:00","events":[{"ev""");
Try("a letter was changed", whole.Replace("copy lent", "copy lend"));
Try("a line was deleted", whole.Replace(whole.Split('\n')[3] + "\n", ""));
Try("another kind of file", "Dear Ana, thank you for the book");
Try("a file from the future", whole.Replace("\"version\":1", "\"version\":2"));
Directory.Delete(folder, recursive: true);

static void Work(EventFile file, params Command[] commands)
{
    var desk = (Desk)Desk.Open(file, new Rulebook(new Policy()), new FixedClock()).Value!;
    foreach (Command command in commands)
    {
        desk.Handle(command);
    }
}

void Try(string what, string content)
{
    File.WriteAllText(path, content);
    Console.WriteLine($"{what}:\n  {Look()}\n  the file is {(File.ReadAllText(path) == content ? "unchanged" : "shorter now")}");
}

string Look()
{
    Result<EventFile> opened = EventFile.Open(path);
    if (opened is not EventFile file)
    {
        return ((Problem)opened.Value!).Message;
    }
    using (file)
    {
        return Desk.Open(file, new Rulebook(new Policy()), new FixedClock()) switch
        {
            Desk desk => $"{desk.History.Count} entries, and for Mia there is {desk.Library.AccountOf(new MemberId(1))!.Ready[0].Title.Name}",
            Problem(var message) => message,
        };
    }
}

internal sealed class FixedClock : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(2027, 3, 1, 9, 0, 0, TimeSpan.Zero);
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
