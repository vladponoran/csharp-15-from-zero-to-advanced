// Listing 17.12: Overriding and hiding side by side
Book book = new Book();
Item item = book;          // the same object, through a variable of the base type
object obj = book;

Console.WriteLine($"Through Book:   Describe() = {book.Describe(),-5} Code() = {book.Code()}");
Console.WriteLine($"Through Item:   Describe() = {item.Describe(),-5} Code() = {item.Code()}");
Console.WriteLine($"Through object: ToString() = {obj}");
Console.WriteLine($"Item.Report():  {item.Report()}");
Console.WriteLine($"Book.Both():    {book.Both()}");

Console.WriteLine($"Hidden field:   book.Shelf = {book.Shelf}, ((Item)book).Shelf = {((Item)book).Shelf}");

class Item
{
    public string Shelf = "A-1";

    public virtual string Describe() => "item";
    public string Code() => "I-100";

    // Code inside the base class calls both methods on "this"
    public string Report() => $"{Describe()} {Code()}";

    public override string ToString() => $"Item({Describe()}, {Code()})";
}

class Book : Item
{
    public new string Shelf = "B-7";              // a second field: the object now has two

    public override string Describe() => "book";  // replaces Item.Describe everywhere
    public new string Code() => "B-200";          // a new method that hides Item.Code

    // Inside Book, base reaches the hidden member
    public string Both() => $"{Code()} / {base.Code()}";
}
