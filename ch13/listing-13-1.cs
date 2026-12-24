// Listing 13.1: a first class: fields, methods and two objects
Book first = new Book();
first.Title = "The C Programming Language";
first.Author = "Kernighan and Ritchie";
first.Pages = 272;

Book second = new Book();
second.Title = "Structure and Interpretation of Computer Programs";
second.Author = "Abelson and Sussman";
second.Pages = 657;

first.Describe();
second.Describe();
second.Read(100);
second.Read(250);
second.Describe();
first.Describe();                                   // the first book was not affected
Console.WriteLine($"first.IsLong(): {first.IsLong()}, second.IsLong(): {second.IsLong()}");

// The class: a blueprint for objects. Type declarations come after the top-level statements.
class Book
{
    public string Title = "";
    public string Author = "";
    public int Pages;
    public int PagesRead;                           // starts at 0 in every new Book

    public void Read(int pages)
    {
        PagesRead = Math.Min(PagesRead + pages, Pages);
    }

    public bool IsLong()
    {
        return Pages > 500;
    }

    public void Describe()
    {
        Console.WriteLine($"{Title} by {Author}: {PagesRead} of {Pages} pages read");
    }
}
