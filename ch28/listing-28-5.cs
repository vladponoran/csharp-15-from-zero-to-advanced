// Listing 28.5: strings, arrays and covariance
string word = "Dune";
foreach (char c in word)                                      // compiled as a for loop over the indices
{
    Console.Write($"{c}.");
}
Console.WriteLine();
IEnumerable<char> letters = word;                             // string implements IEnumerable<char>
Console.WriteLine($"string as IEnumerable<char>:  {letters.GetEnumerator().GetType().Name}");

int[] years = [1965, 1815];
IEnumerable<int> yearSequence = years;                        // so does every array
Console.WriteLine($"int[] as IEnumerable<int>:    {yearSequence.GetEnumerator().GetType().Name}");
List<int> yearList = [1965, 1815];
Console.WriteLine($"List<int>.GetEnumerator():    {yearList.GetEnumerator().GetType()}");

int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };
foreach (int cell in grid)                                    // every element, row after row
{
    Console.Write($"{cell} ");
}
Console.WriteLine($"| {grid.Length} elements");

// IEnumerable<out T> is covariant: a sequence of books is a sequence of publications.
IEnumerable<Book> books = [new("Dune", 1965), new("Emma", 1815)];
IEnumerable<Publication> publications = books;                // no copy: the same object
IEnumerable<object> objects = books;
Console.WriteLine($"same object: {ReferenceEquals(books, publications)}, {ReferenceEquals(books, objects)}");
foreach (Publication p in publications)
{
    Console.Write($"{p.Title} ");
}
Console.WriteLine();

// Covariance works only for reference types: an int is not an object reference.
object boxedYears = years;
Console.WriteLine($"int[] is IEnumerable<object>:    {boxedYears is IEnumerable<object>}");
object titles = new[] { "Dune", "Emma" };
Console.WriteLine($"string[] is IEnumerable<object>: {titles is IEnumerable<object>}");

abstract record Publication(string Title, int Year);
record Book(string Title, int Year) : Publication(Title, Year);
