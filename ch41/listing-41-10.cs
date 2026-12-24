// Listing 41.10: an iterator that opens a file, and closes it whatever happens
string folder = Directory.CreateDirectory("files-41-10").FullName;
string path = Path.Combine(folder, "books.txt");
File.WriteAllText(path, """
    # title;year
    Dune;1965

    Emma;1815
    Kim;MCMI
    Ulysses;1922
    """);

Console.WriteLine($"all:       {string.Join(", ", Read(path).Select(b => $"{b.Number}: {b.Title}"))}");
Console.WriteLine($"the first: {Read(path).First().Title}");
try
{
    foreach (var book in Read(path))
    {
        Console.WriteLine($"born in    {int.Parse(book.Year)}");
    }
}
catch (FormatException)
{
    Console.WriteLine("a bad year ends the loop");
}

IEnumerable<(int Number, string Title, string Year)> nothing = Read(Path.Combine(folder, "missing.txt"));
Console.WriteLine("no exception yet");
try
{
    nothing.Count();
}
catch (FileNotFoundException e)
{
    Console.WriteLine($"{e.GetType().Name}, at the first element");
}
Directory.Delete(folder, recursive: true);

// The numbers of the lines are those of the file, so that a message can name them.
static IEnumerable<(int Number, string Title, string Year)> Read(string path)
{
    using var reader = new StreamReader(path);
    try
    {
        for (int number = 1; reader.ReadLine() is string line; number++)
        {
            if (line.Split(';') is [var title, var year] && !line.StartsWith('#'))
            {
                yield return (number, title, year);
            }
        }
    }
    finally
    {
        Console.WriteLine("  (closing the file)");
    }
}
