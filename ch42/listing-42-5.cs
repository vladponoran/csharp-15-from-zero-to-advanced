// Listing 42.5: texts that cannot be read, and what the exception knows
#:property PublishAot=false
using System.Text.Json;

Read("""[{"Title":"Dune","Year":1965},{"Title":"Emma","Year":"MDCCCXV"}]""");
Read("""[{"Title":"Dune","Year":19650000000}]""");
Read("""[{"Title":"Dune","Year":1965.5}]""");
Read("""[{"Title":"Dune","Year":null}]""");
Read("""[{"Title":"Dune","Year":1965},]""");
Read("""[{'Title':'Dune'}]""");
Read("""[{"Title":"Dune","Year":01965}]""");
Read("""[{"Title":"Dune" """);
Read("""{"Title":"Dune","Year":1965}""");
Read("");

static void Read(string json)
{
    try
    {
        Console.WriteLine($"{JsonSerializer.Deserialize<Book[]>(json)!.Length} books");
    }
    catch (JsonException e)
    {
        Console.WriteLine($"{(json == "" ? "(an empty text)" : json)}\n  line {e.LineNumber}, byte {e.BytePositionInLine}, path {e.Path}\n  {e.Message}");
    }
}

record Book(string Title, int Year);
