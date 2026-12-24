// Listing 32.3: Count, Sum and Average: overloads, types, overflow, empty sequences and nulls
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Book[] books =
[
    new("Dune", "Herbert", 1965, 412, 9.99m),
    new("Emma", "Austen", 1815, 474, 7.50m),
    new("Persuasion", "Austen", 1817, 249, 6.25m),
    new("Neuromancer", "Gibson", 1984, 271, 8.75m),
];

// Count and LongCount, with and without a condition
Console.WriteLine($"Count(): {books.Count()}, Count(Austen): {books.Count(b => b.Author == "Austen")}, LongCount(): {books.LongCount()}");

// TryGetNonEnumeratedCount: the count only if it is known without enumerating
List<Book> list = [.. books];
Console.WriteLine($"known count of a list: {list.TryGetNonEnumeratedCount(out int n1)} {n1}");
Console.WriteLine($"known count of a Where: {list.Where(b => b.Year > 1900).TryGetNonEnumeratedCount(out int n2)} {n2}");

// Sum with a selector; the type of the result is the type of the selector
int pages = books.Sum(b => b.Pages);
decimal value = books.Sum(b => b.Price);
Console.WriteLine($"pages: {pages}, value: {value}");

// Average of int values is a double; of decimal values, a decimal
double averagePages = books.Average(b => b.Pages);
decimal averagePrice = books.Average(b => b.Price);
Console.WriteLine($"average pages: {averagePages}, average price: {averagePrice}");

// Sum of int values is checked: it does not wrap around silently
int[] big = [int.MaxValue, 1];
try
{
    Console.WriteLine(big.Sum());
}
catch (OverflowException e)
{
    Console.WriteLine($"Sum of int: {e.Message}");
}
Console.WriteLine($"Sum as long: {big.Sum(n => (long)n)}");

// Empty sequences: Sum returns 0, Average throws
int[] none = [];
Console.WriteLine($"Sum of nothing: {none.Sum()}");
try
{
    Console.WriteLine(none.Average());
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Average of nothing: {e.Message}");
}

// Nullable values: null items are skipped, and an empty average is null instead of an error
int?[] ratings = [4, null, 5, null, 3];
Console.WriteLine($"ratings: Sum {ratings.Sum()}, Average {ratings.Average()}, Count {ratings.Count()}");
int?[] noRatings = [null, null];
Console.WriteLine($"no ratings: Sum {noRatings.Sum()}, Average {noRatings.Average()?.ToString() ?? "null"}");

record Book(string Title, string Author, int Year, int Pages, decimal Price);
