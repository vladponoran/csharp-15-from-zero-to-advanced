// Exercise 32.4: sets, partitions and pairs on two reading lists
string[] ana = ["Dune", "Emma", "Kim", "Ulysses", "emma", "Beloved"];
string[] ion = ["kim", "Ivanhoe", "DUNE", "Persuasion", "Ivanhoe"];
StringComparer anyCase = StringComparer.OrdinalIgnoreCase;

// (a) LINQ's set operators, ignoring case: new sequences, the arrays unchanged
Console.WriteLine($"either: {string.Join(", ", ana.Union(ion, anyCase))}");
Console.WriteLine($"both:   {string.Join(", ", ana.Intersect(ion, anyCase))}");
Console.WriteLine($"only Ana: {string.Join(", ", ana.Except(ion, anyCase))}; only Ion: {string.Join(", ", ion.Except(ana, anyCase))}");

// (b) The symmetric difference: with LINQ, and with HashSet's method, which changes the set
var linq = ana.Except(ion, anyCase).Union(ion.Except(ana, anyCase), anyCase);
var set = new HashSet<string>(ana, anyCase);
set.SymmetricExceptWith(ion);
Console.WriteLine($"symmetric, LINQ:    {string.Join(", ", linq)}");
Console.WriteLine($"symmetric, HashSet: {string.Join(", ", set)}");
Console.WriteLine($"same items: {set.SetEquals(linq)}");

// (c) Pages of a merged, sorted list, with Skip/Take and with Chunk
string[] all = [.. ana.Union(ion, anyCase).Order(anyCase)];
const int Size = 3;
var bySkip = Enumerable.Range(0, (all.Length + Size - 1) / Size).Select(p => all.Skip(p * Size).Take(Size).ToArray());
var byChunk = all.Chunk(Size);
Console.WriteLine($"pages: {string.Join(" | ", byChunk.Select(p => string.Join(", ", p)))}");
Console.WriteLine($"Skip/Take gives the same pages: {bySkip.Zip(byChunk).All(p => p.First.SequenceEqual(p.Second))} ({bySkip.Count()} and {byChunk.Count()} pages)");

// (d) Three parallel lists paired with Zip, then numbered with Index
string[] titles = ["Dune", "Emma", "Kim", "Ulysses"];
int[] years = [1965, 1815, 1901];
string[] authors = ["Herbert", "Austen", "Kipling", "Joyce"];
foreach ((int i, (string title, int year, string author)) in titles.Zip(years, authors).Index())
{
    Console.WriteLine($"{i + 1}. {title} ({author}, {year})");
}
