// Listing 3.9: declaring your own namespaces
using Library.Catalog;

Book book = new("Dune", "Frank Herbert");
Console.WriteLine(book.Describe());
Console.WriteLine(typeof(Book).FullName);
Console.WriteLine(typeof(Library.Members.Member).FullName);

namespace Library.Catalog
{
    class Book(string title, string author)
    {
        public string Describe() => $"{title} by {author}";
    }
}

namespace Library.Members
{
    class Member;
}
