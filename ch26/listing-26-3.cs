// Listing 26.3: inserting, removing and searching
List<string> queue = ["Ana", "Ion", "Maria"];
queue.Insert(0, "Elena");                            // at the front: every element moves one place
queue.Insert(queue.Count, "Radu");                   // Insert at Count is the same as Add
queue.InsertRange(2, ["Vlad", "Ioana"]);
Show("after inserts", queue);

queue.AddRange(["Dan", "Ion"]);                      // "Ion" is now in the list twice
Show("after AddRange", queue);

Console.WriteLine($"IndexOf Ion:     {queue.IndexOf("Ion")}");
Console.WriteLine($"LastIndexOf Ion: {queue.LastIndexOf("Ion")}");
Console.WriteLine($"IndexOf Petru:   {queue.IndexOf("Petru")}");
Console.WriteLine($"Contains Dan:    {queue.Contains("Dan")}");

Console.WriteLine($"Remove Ion:      {queue.Remove("Ion")}");   // only the first occurrence
Console.WriteLine($"Remove Petru:    {queue.Remove("Petru")}");
Show("after Remove", queue);

queue.RemoveAt(0);                                   // by position
queue.RemoveRange(1, 2);                             // two elements, starting at index 1
Show("after RemoveAt", queue);

List<Book> books = [new("Dune", 1965), new("Emma", 1815)];
var wanted = new Book("Emma", 1815);                 // a different object with the same values
Console.WriteLine($"records:         IndexOf {books.IndexOf(wanted)}, Remove {books.Remove(wanted)}, Count {books.Count}");

try
{
    queue.Insert(10, "Mihai");
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

try
{
    queue.RemoveRange(2, 5);
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static void Show(string label, List<string> list) =>
    Console.WriteLine($"{label + ":",-17}{string.Join(", ", list)} (Count {list.Count})");

record Book(string Title, int Year);
