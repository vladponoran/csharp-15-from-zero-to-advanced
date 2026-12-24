// Listing 34.11: property patterns that the compiler refuses (build only)
var book = new Book("Dune", 1965);
object anything = book;
Pet pet = new Dog("Rex");

// The member must exist on the static type of the input, be readable and be accessible
Console.WriteLine(book is { Pages: 412 });
Console.WriteLine(anything is { Title: "Dune" });
Console.WriteLine(book is { Code: 7 });
Console.WriteLine(book is { Shelf: 3 });

// Each subpattern must suit the member's type
Console.WriteLine(book is { Year: "1965" });
Console.WriteLine(book is { Year.Length: 4 });

// Contradictions are found, as for any pattern
Console.WriteLine(book is { Year: 1965, Year: 1966 });

// On a union, names are looked up on the union, not on its contents
Console.WriteLine(pet is { Name: "Rex" });

record Book(string Title, int Year)
{
    public int Code { set { } }                       // write-only
    private int Shelf => 3;
}
record Dog(string Name);
record Cat(string Name);
union Pet(Dog, Cat);
