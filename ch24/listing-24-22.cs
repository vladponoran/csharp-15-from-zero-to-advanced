// Listing 24.22: generic extension methods and generic extension blocks
using System.Reflection;

int[] years = [1965, 1969, 1974];
string[] titles = ["Dune"];

Console.WriteLine($"second year: {years.SecondOr(-1)}, second title: {titles.SecondOr("(none)")}");
Console.WriteLine($"years: {years.Describe()}, titles empty: {titles.IsEmpty}");
Console.WriteLine($"with a separator: {years.JoinWith('|')}");

foreach (MethodInfo method in typeof(ArrayExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static))
{
    Console.WriteLine($"  {method}");
}

static class ArrayExtensions
{
    // the classic form: the type parameter belongs to the method
    public static T SecondOr<T>(this T[] items, T fallback) => items.Length > 1 ? items[1] : fallback;

    // the block form: T belongs to the block, TSeparator to one member
    extension<T>(T[] items)
    {
        public bool IsEmpty => items.Length == 0;

        public string Describe() => $"{items.Length} items of type {typeof(T).Name}";

        public string JoinWith<TSeparator>(TSeparator separator) => string.Join($"{separator}", items);
    }
}
