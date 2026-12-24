// Listing 32.17: Chunk splits a sequence into arrays; Zip pairs sequences; Index numbers the items
string[] titles = ["Dune", "Emma", "Kim", "Ulysses", "Beloved", "Ivanhoe", "Persuasion"];

// Chunk: arrays of at most the given size; the last one holds what is left (InPages of section 28.5)
foreach (string[] page in titles.Chunk(3))
{
    Console.WriteLine($"page of {page.Length}: {string.Join(", ", page)}");
}
try
{
    titles.Chunk(0);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Chunk(0): {e.GetType().Name} for '{e.ParamName}', at the call");
}

// Zip: the parallel arrays of section 8.3, paired item by item; the shorter sequence decides the length
string[] names = ["Ana", "Ion", "Maria"];
int[] scores = [72, 95, 88, 100];
Console.WriteLine($"Zip:           {string.Join(", ", names.Zip(scores))}");
Console.WriteLine($"with selector: {string.Join(", ", names.Zip(scores, (n, s) => $"{n}={s}"))}");
char[] grades = ['C', 'A', 'B'];
foreach ((string name, int score, char grade) in names.Zip(scores, grades))
{
    Console.WriteLine($"  {name,-6}{score,4} {grade}");
}

// Zip of a sequence with itself, shifted by one: each item with the next
int[] readings = [10, 12, 9, 15, 15];
Console.WriteLine($"changes: {string.Join(" ", readings.Zip(readings.Skip(1), (a, b) => b - a))}");

// Index: each item with its position, as a tuple (Index, Item)
foreach ((int index, string title) in titles.Index().Where(p => p.Item.Length > 4))
{
    Console.WriteLine($"  #{index}: {title}");
}
