// Listing 27.11: ImmutableArray<T> is a struct around an array
using System.Collections.Immutable;

ImmutableArray<string> notSet = default;                     // a struct whose array reference is null
Console.WriteLine($"default:   IsDefault {notSet.IsDefault}, IsDefaultOrEmpty {notSet.IsDefaultOrEmpty}");
try
{
    Console.WriteLine(notSet.Length);
}
catch (NullReferenceException e)
{
    Console.WriteLine($"Length:    {e.GetType().Name}");
}
ImmutableArray<string> empty = [];
Console.WriteLine($"empty:     IsDefault {empty.IsDefault}, Length {empty.Length}");

ImmutableArray<string> a = ["Dune", "Emma"];
ImmutableArray<string> b = ["Dune", "Emma"];
ImmutableArray<string> c = a;                                // copies the struct: the same array inside
Console.WriteLine($"a == b:    {a == b}, a == c: {a == c}, same elements: {Same(a, b)}");

ImmutableArray<Book> books = [new Book("Dune", 1965), new Book("Emma", 1815)];
ImmutableArray<Publication> publications = ImmutableArray<Publication>.CastUp(books); // no copy
Console.WriteLine($"CastUp:    {publications.Length} publications, first {publications[0].Title}");
ImmutableArray<Book> back = publications.As<Book>();          // checks the real array type
ImmutableArray<Magazine> wrong = publications.As<Magazine>(); // not an array of magazines
Console.WriteLine($"As<Book>:  IsDefault {back.IsDefault}; As<Magazine>: IsDefault {wrong.IsDefault}");
// ImmutableArray<Publication> error = books;                 // error CS0029: a struct is not covariant

var first = new Shelf("A", ["Dune", "Emma"]);
var second = new Shelf("A", ["Dune", "Emma"]);
Console.WriteLine($"records:   {first == second}");          // the record compares the arrays by reference

static bool Same(ImmutableArray<string> x, ImmutableArray<string> y)
{
    if (x.Length != y.Length)
    {
        return false;
    }
    for (int i = 0; i < x.Length; i++)
    {
        if (x[i] != y[i])
        {
            return false;
        }
    }
    return true;
}

abstract record Publication(string Title);
record Book(string Title, int Year) : Publication(Title);
record Magazine(string Title, int Issue) : Publication(Title);
record Shelf(string Code, ImmutableArray<string> Titles);
