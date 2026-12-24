// Exercise 41.4: reading and writing CSV
using System.Text;

string text = """
    title,author,note
    Dune,"Herbert, Frank",classic
    "The ""Big"" Book",,"two
    lines"

    Emma,Austen,""
    """;
foreach (string[] fields in Csv.Read(new StringReader(text)))
{
    Console.WriteLine($"{fields.Length}: {string.Join(" | ", fields.Select(f => f.ReplaceLineEndings("\\n")))}");
}

// Whatever is written can be read again
var random = new Random(41);
int wrong = 0;
for (int round = 0; round < 1_000; round++)
{
    string[] row = [.. Enumerable.Range(0, 1 + random.Next(4)).Select(_ => string.Concat(Enumerable.Range(0, random.Next(5)).Select(_ => "a,\"\r\n "[random.Next(6)])))];
    wrong += Csv.Read(new StringReader(Csv.Format(row) + "\r\n")).Single().SequenceEqual(row) ? 0 : 1;
}
Console.WriteLine($"rows that changed on the way: {wrong}");
try
{
    Csv.Read(new StringReader("Dune,\"Herbert")).Count();
}
catch (InvalidDataException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static class Csv
{
    public static IEnumerable<string[]> Read(TextReader reader)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        bool quoted = false, any = false;                          // inside quotes; something has been seen in this row
        while (reader.Read() is int next && next >= 0)
        {
            char c = (char)next;
            if (quoted)
            {
                if (c != '"')
                {
                    field.Append(c);                               // commas and line ends are ordinary characters here
                }
                else if (reader.Peek() == '"')
                {
                    field.Append((char)reader.Read());             // two quotes stand for one
                }
                else
                {
                    quoted = false;
                }
                continue;
            }
            switch (c)
            {
                case '"':
                    quoted = any = true;
                    break;
                case ',':
                    EndField();
                    any = true;
                    break;
                case '\r' or '\n':
                    if (any)
                    {
                        EndField();
                        yield return [.. fields];
                        fields.Clear();
                        any = false;
                    }
                    break;                                         // an empty line, or the second half of \r\n
                default:
                    field.Append(c);
                    any = true;
                    break;
            }
        }
        if (quoted)
        {
            throw new InvalidDataException("the text ends inside quotes");
        }
        if (any)
        {
            EndField();
            yield return [.. fields];
        }

        void EndField()
        {
            fields.Add(field.ToString());
            field.Clear();
        }
    }

    public static string Format(IEnumerable<string> fields) => string.Join(",", fields.Select(Quote));

    private static string Quote(string field) =>
        field == "" || field.Any(c => c is ',' or '"' or '\r' or '\n') ? $"\"{field.Replace("\"", "\"\"")}\"" : field;
}
