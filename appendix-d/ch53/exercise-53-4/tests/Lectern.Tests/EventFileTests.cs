using System.Text.Json.Serialization;
using Lectern.Storage;
using static Lectern.Tests.Story;

namespace Lectern.Tests;

public sealed class EventFileTests : IDisposable
{
    private const string Head = """{"format":"lectern","version":1}""" + "\n";
    private const string Dune = """{"at":"2027-03-01T09:00:00+00:00","events":[{"event":"title added","title":{"type":"book","author":"Frank Herbert","pages":412,"ean":"9780441013593","name":"Dune","year":1965}}]}""" + "\n";

    private readonly string folder = Path.Combine(AppContext.BaseDirectory, "test-files", Guid.NewGuid().ToString("N"));
    private readonly string path;

    public EventFileTests()
    {
        Directory.CreateDirectory(folder);
        path = Path.Combine(folder, "events.jsonl");
    }

    public void Dispose() => Directory.Delete(folder, recursive: true);         // only what this test has created

    private static readonly Event[] oneOfEach =
    [
        new TitleAdded(new Book(DuneNumber, "Dune", 1965, "Frank Herbert", 412)),
        new TitleAdded(new AudioBook(EmmaNumber, "Emma \"live\"", 1815, "Jane Austen", "Mia Șerban", 960)),
        new TitleAdded(new Game(HarborNumber, "Harbor Master", 2024, 2, 4)),
        new CopyAdded(Dune1, DuneNumber),
        new CopyWithdrawn(Dune1, "lost"),
        new MemberJoined(Mia, "Mia Șerban", MemberKind.Child, Day(365)),
        new MembershipExtended(Mia, Day(730)),
        new CopyLent(Dune1, Mia, Day(21)),
        new LoanRenewed(Dune1, Day(42)),
        new CopyReturned(Dune1),
        new HoldPlaced(DuneNumber, Ana),
        new HoldCancelled(DuneNumber, Ana),
        new CopySetAside(Dune1, Ana, Day(5)),
        new CopyReleased(Dune1),
        new FeeCharged(Ana, new Money(2.40m), Dune1),
        new FeePaid(Ana, new Money(2.4m)),
        new LoanUndone(Dune1, Ana, "the wrong number"),
        new FeeWaived(Ana, new Money(0.20m), "the library was closed"),
    ];

    [Fact]
    public void What_was_written_can_be_read()
    {
        var at = new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero);
        using (EventFile file = Assert.IsType<EventFile>(EventFile.Open(path).Value))
        {
            file.Append(new Entry(at, [.. oneOfEach]));
        }
        using EventFile again = Assert.IsType<EventFile>(EventFile.Open(path).Value);
        Entry entry = Assert.Single(again.Entries);
        Assert.Equal(at, entry.At);
        Assert.Equal(oneOfEach, entry.Events);
    }

    // The compiler does not know that a new event also needs a name for the file.
    [Theory]
    [InlineData(typeof(Event))]
    [InlineData(typeof(Title))]
    public void Every_case_has_a_name_and_a_test(Type hierarchy)
    {
        IEnumerable<Type> cases = hierarchy.Assembly.GetTypes().Where(type => type.BaseType == hierarchy).OrderBy(type => type.Name);
        IEnumerable<Type> named = hierarchy.GetCustomAttributes(typeof(JsonDerivedTypeAttribute), inherit: false)
            .Select(attribute => ((JsonDerivedTypeAttribute)attribute).DerivedType).OrderBy(type => type.Name);
        IEnumerable<Type> tested = oneOfEach.Concat(oneOfEach.OfType<TitleAdded>().Select(added => (object)added.Title))
            .Select(value => value.GetType()).Where(type => type.BaseType == hierarchy).Distinct().OrderBy(type => type.Name);
        Assert.Equal(cases, named);
        Assert.Equal(cases, tested);
    }

    // The file of version 1, written by hand. If this test fails, the files of our users can no longer be read.
    [Fact]
    public void A_file_of_the_first_version_can_be_read()
    {
        File.WriteAllText(path, Head + Dune);
        using EventFile file = Assert.IsType<EventFile>(EventFile.Open(path).Value);
        Assert.Equal([oneOfEach[0]], Assert.Single(file.Entries).Events);
    }

    [Fact]
    public void Old_and_new_books_stand_in_one_file()
    {
        File.WriteAllText(path, Head + Dune + Dune.Replace("\"pages\":412", "\"pages\":412,\"language\":\"ro\"", StringComparison.Ordinal));
        using EventFile file = Assert.IsType<EventFile>(EventFile.Open(path).Value);
        Assert.Equal([null, "ro"], file.Entries.SelectMany(entry => entry.Events).Select(happened => ((Book)((TitleAdded)happened).Title).Language));
    }

    // As if the power had failed at any moment: what was finished is there, and the rest is gone.
    [Fact]
    public void A_file_can_end_anywhere()
    {
        string complete = Head + Dune + Dune;                                   // only the file is tested here, not the sense of it
        for (int length = 0; length <= complete.Length; length++)
        {
            File.WriteAllText(path, complete[..length]);
            using EventFile file = Assert.IsType<EventFile>(EventFile.Open(path).Value);
            Assert.Equal(Math.Max(0, complete[..length].Count(c => c == '\n') - 1), file.Entries.Count);
            Assert.Equal(Head.Length + (file.Entries.Count * Dune.Length), new FileInfo(path).Length);
        }
    }

    [Theory]
    [InlineData("a letter to my aunt", "line 1: this is not a file of Lectern")]
    [InlineData("a letter\nto my aunt\n", "line 1: this is not a file of Lectern")]
    [InlineData("""{"format":"lectern","version":2}""" + "\n", "line 1: version 2 is unknown, this program reads version 1")]
    [InlineData(Head + "null\n", "line 2: something is null")]
    [InlineData(Head + """{"at":"2027-03-01T09:00:00Z","events":[null]}""" + "\n", "line 2: something is null")]
    [InlineData(Head + """{"at":"2027-03-01T09:00:00Z"}""" + "\n", "line 2: ")]
    [InlineData(Head + Dune + "half a li\n" + Dune, "line 3: ")]
    [InlineData(Head + """{"at":"2027-03-01T09:00:00Z","events":[{"event":"copy stolen","copy":1}]}""" + "\n", "line 2: ")]
    [InlineData(Head + """{"at":"2027-03-01T09:00:00Z","events":[{"copy":1}]}""" + "\n", "line 2: ")]
    [InlineData(Head + """{"at":"2027-03-01T09:00:00Z","events":[{"event":"copy returned","copy":1,"by":2}]}""" + "\n", "line 2: ")]
    [InlineData(Head + """{"at":"2027-03-01T09:00:00Z","events":[{"event":"fee paid","member":1,"amount":0.333}]}""" + "\n", "line 2: 0.333 is not an amount of money")]
    [InlineData(Head + """{"at":"2027-03-01T09:00:00Z","events":[{"event":"hold placed","ean":"9780441013594","member":1}]}""" + "\n", "line 2: 9780441013594 has a wrong digit")]
    [InlineData(Head + """{"at":"2027-03-01T09:00:00Z","events":[{"event":"member joined","member":1,"name":"Ana","kind":7,"until":"2028-03-01"}]}""" + "\n", "line 2: ")]
    public void A_damaged_file_is_a_problem_and_stays_as_it_is(string content, string expected)
    {
        File.WriteAllText(path, content);
        Assert.StartsWith($"events.jsonl, {expected}", Assert.IsType<Problem>(EventFile.Open(path).Value).Message);
        Assert.Equal(content, File.ReadAllText(path));
    }

    [Fact]
    public void Only_one_program_can_write()
    {
        using EventFile file = Assert.IsType<EventFile>(EventFile.Open(path).Value);
        Assert.Throws<IOException>(() => EventFile.Open(path));
    }
}
