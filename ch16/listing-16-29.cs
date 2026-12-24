// Listing 16.29: sealed classes and what the compiler refuses
Isbn isbn = new Isbn("978-0441172719");
Console.WriteLine(isbn.Value);

sealed class Isbn                                   // no class may derive from Isbn
{
    public Isbn(string value) => Value = value;

    public string Value { get; }
    protected int checks;                           // CS0628 (warning): protected in a sealed class
}

class CheckedIsbn : Isbn { }                        // CS0509: Isbn is sealed
class Name : string { }                             // CS0509: string is sealed as well
static class Tools { }
class MoreTools : Tools { }                         // CS0709: a static class is sealed and abstract
sealed static class Helpers { }                     // CS0441: static already implies sealed
