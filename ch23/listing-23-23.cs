// Listing 23.23: one extension block for arrays of every element type
int[] numbers = [4, 8, 15, 16, 23, 42];
string[] titles = ["Dune", "Emma"];
string[] none = [];

Console.WriteLine($"numbers: first {numbers.FirstOr(-1)}, last {numbers.LastOr(-1)}, empty: {numbers.IsEmpty}");
Console.WriteLine($"titles:  first {titles.FirstOr("?")}, last {titles.LastOr("?")}, empty: {titles.IsEmpty}");
Console.WriteLine($"none:    first {none.FirstOr("?")}, last {none.LastOr("?")}, empty: {none.IsEmpty}");

static class ArrayExtensions
{
    // T stands for the element type: int for numbers, string for titles (Chapter 24)
    extension<T>(T[] items)
    {
        public bool IsEmpty => items.Length == 0;
        public T FirstOr(T fallback) => items.Length > 0 ? items[0] : fallback;
        public T LastOr(T fallback) => items.Length > 0 ? items[^1] : fallback;
    }
}
