// Listing 42.6: files: a whole document, and one element after another
#:property PublishAot=false
using System.Text.Json;

string folder = Directory.CreateDirectory("files-42-6").FullName;
string path = Path.Combine(folder, "books.json"), lines = Path.Combine(folder, "books.jsonl");
IEnumerable<Book> books = Enumerable.Range(1, 1_000).Select(n => new Book($"Book {n}", 1900 + n % 125));

// Into a stream, as UTF-8, without a string in between
await using (FileStream stream = File.Create(path))
{
    await JsonSerializer.SerializeAsync(stream, books);
}
await using (FileStream stream = File.OpenRead(path))
{
    Book[] all = (await JsonSerializer.DeserializeAsync<Book[]>(stream))!;
    Console.WriteLine($"all at once: {all.Length} books, the last one is {all[^1]}");
}

// The array is taken apart while it is being read
await using (FileStream stream = File.OpenRead(path))
{
    await foreach (Book? book in JsonSerializer.DeserializeAsyncEnumerable<Book>(stream))
    {
        if (book is { Year: 1925 })
        {
            Console.WriteLine($"one by one: found {book}, position {stream.Position} of {stream.Length}");
            break;
        }
    }
}

// JSON Lines: one value on each line (writing is new in .NET 11)
await using (FileStream stream = File.Create(lines))
{
    await JsonSerializer.SerializeAsyncEnumerable(stream, books.ToAsyncEnumerable(), topLevelValues: true);
}
await File.AppendAllTextAsync(lines, JsonSerializer.Serialize(new Book("One more", 2027)) + "\n");
Console.WriteLine($"lines: {File.ReadLines(lines).Count()}, the first: {File.ReadLines(lines).First()}");
await using (FileStream stream = File.OpenRead(lines))
{
    int count = await JsonSerializer.DeserializeAsyncEnumerable<Book>(stream, topLevelValues: true).CountAsync();
    Console.WriteLine($"read again: {count} books");
}
Directory.Delete(folder, recursive: true);

record Book(string Title, int Year);
