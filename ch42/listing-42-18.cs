// Listing 42.18: how an object is built, and what is lost without a word
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

Try<Positional>();
Try<TwoConstructors>();
Try<Marked>();
Try<WrongName>();
Try<PrivateSetter>();
Try<IncludedSetter>();
Try<ReadOnlyList>();
Try<FilledList>();
Try<IBook>();

static void Try<T>()
{
    string json = """{"Title":"Dune","Copies":[3,4]}""";
    try
    {
        T value = JsonSerializer.Deserialize<T>(json)!;
        Console.WriteLine($"{typeof(T).Name,-16}{JsonSerializer.Serialize(value)}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"{typeof(T).Name,-16}{e.GetType().Name}:\n  {e.Message.Split(" Type '")[0]}");
    }
}

record Positional(string Title, int[] Copies);

class TwoConstructors
{
    public TwoConstructors(string title) : this(title, []) { }
    public TwoConstructors(string title, int[] copies) => (Title, Copies) = (title, copies);
    public string Title { get; }
    public int[] Copies { get; }
}

class Marked
{
    public Marked(string title) : this(title, []) { }
    [JsonConstructor]
    public Marked(string title, int[] copies) => (Title, Copies) = (title, copies);
    public string Title { get; }
    public int[] Copies { get; }
}

class WrongName(string name)                                       // which property does name belong to?
{
    public string Title => name;
}

class PrivateSetter
{
    public string Title { get; private set; } = "?";
}

class IncludedSetter
{
    [JsonInclude]
    public string Title { get; private set; } = "?";
}

class ReadOnlyList
{
    public List<int> Copies { get; } = [1];
}

[JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
class FilledList
{
    public List<int> Copies { get; } = [1];
}

interface IBook
{
    string Title { get; }
}
