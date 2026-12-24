// Listing 46.16: what a span can do
int[] years = [1965, 1815, 1901, 1869, 1969, 1817];
Span<int> view = years;

Console.WriteLine($"1901 at {view.IndexOf(1901)}, contains 1922: {view.Contains(1922)}, how often 1815: {view.Count(1815)}");
Console.WriteLine($"smallest: {view.Min()}, largest: {view.Max()}");
view[..3].Sort();                                              // only the first three
Console.WriteLine($"sorted at the front: {string.Join(" ", years)}");
view[3..].Reverse();
Console.WriteLine($"reversed at the end: {string.Join(" ", years)}");

int[] target = new int[4];
view[..4].CopyTo(target);
Console.WriteLine($"copied: {string.Join(" ", target)}, 6 numbers into 4 places: {view.TryCopyTo(target)}");
view[..5].CopyTo(view[1..]);                                   // the two overlap, and it works
Console.WriteLine($"moved by one place: {string.Join(" ", years)}");

// Two kinds of equality
ReadOnlySpan<char> first = "Dune", second = new string("Dune");
Console.WriteLine($"== asks for the same place: {first == second}, SequenceEqual for the same content: {first.SequenceEqual(second)}");
Console.WriteLine($"without upper and lower case: {first.Equals("DUNE", StringComparison.OrdinalIgnoreCase)}, a pattern: {second is "Dune"}");

ReadOnlySpan<char> line = "  Emma;Austen;1815  ";
Console.WriteLine($"[{line.Trim()}], first semicolon at {line.IndexOf(';')}, starts with a space: {line.StartsWith(' ')}");

// Reading one sorted view: no copy, no LINQ
Span<int> sorted = [1815, 1817, 1869, 1901, 1965];
Console.WriteLine($"1869 at {sorted.BinarySearch(1869)}, before 1900: {sorted[..~sorted.BinarySearch(1900)].Length}");
