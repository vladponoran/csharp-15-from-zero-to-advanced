// Listing 29.14: the methods of List<T>, HashSet<T> and Array that take a delegate
List<int> years = [1965, 1815, 1974, 1817, 1813, 1969];

int firstModern = years.Find(y => y > 1900);              // the first match, or default(T)
int none = years.Find(y => y > 2100);                     // 0: indistinguishable from a real 0
int index = years.FindIndex(y => y > 1900);               // -1 when nothing matches
int lastOld = years.FindLast(y => y < 1900);
List<int> old = years.FindAll(y => y < 1900);             // a new List with every match
Console.WriteLine($"Find: {firstModern}, Find (none): {none}, FindIndex: {index}, FindLast: {lastOld}");
Console.WriteLine($"FindAll: {string.Join(", ", old)}");
Console.WriteLine($"Exists > 1970: {years.Exists(y => y > 1970)}, TrueForAll > 1800: {years.TrueForAll(y => y > 1800)}");

List<string> labels = years.ConvertAll(y => $"'{y % 100:00}");   // a new List<string>, same length
Console.WriteLine($"ConvertAll: {string.Join(" ", labels)}");
years.ForEach(y => Console.Write($"{y / 10 * 10}s "));   // an Action<int> for each element
Console.WriteLine();

years.Sort((a, b) => b.CompareTo(a));                     // Sort(Comparison<T>): newest first
Console.WriteLine($"sorted, newest first: {string.Join(", ", years)}");

int removed = years.RemoveAll(y => y < 1900);             // one pass, the survivors move down
Console.WriteLine($"RemoveAll removed {removed}, left: {string.Join(", ", years)}");

HashSet<string> tags = ["classic", "sci-fi", "draft", "romance", "draft-2"];
int drafts = tags.RemoveWhere(t => t.StartsWith("draft"));
Console.WriteLine($"RemoveWhere removed {drafts}, left: {string.Join(", ", tags)}");

string[] titles = ["Walden", "Emma", "Middlemarch", "Dune"];
string? shortTitle = Array.Find(titles, t => t.Length == 4);
int[] lengths = Array.ConvertAll(titles, t => t.Length);
Array.Sort(titles, (a, b) => a.Length != b.Length ? a.Length - b.Length : string.CompareOrdinal(a, b));
Console.WriteLine($"Array.Find: {shortTitle}, ConvertAll: {string.Join(", ", lengths)}, sorted: {string.Join(", ", titles)}");
