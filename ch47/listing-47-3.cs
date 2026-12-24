// Listing 47.3: the names of a type
Show(typeof(int));
Show(typeof(Library.Book));
Show(typeof(Library.Book.Page));
Show(typeof(Dictionary<string, int>));
Show(typeof(Dictionary<,>));
Show(typeof(string[]));
Show(typeof(int[,]));
Show(typeof(int?));
Show((Name: "Ana", Id: 1).GetType());
Show(new { Title = "Dune", Year = 1965 }.GetType());
Console.WriteLine($"with its assembly: {typeof(Library.Book).AssemblyQualifiedName}");

static void Show(Type type)
{
    Console.WriteLine(type.Name);
    Console.WriteLine($"    namespace {type.Namespace ?? "(none)"}, in full {Shorten(type.FullName)}");
    Console.WriteLine($"    ToString {type}");
}

// The full name of a constructed type contains the version of each assembly, which is long
static string Shorten(string? name) => name is null ? "(none)" : name.Length <= 60 ? name : name[..60] + "...";

namespace Library
{
    class Book
    {
        public class Page;
    }
}
