// Listing 47.2: three ways to a Type
Type fromName = typeof(Book);                                  // the compiler knows the name
Publication something = new Book("Dune", "Frank Herbert");
Type fromObject = something.GetType();                         // the object knows what it is
Type? fromText = Type.GetType("Book");                         // the runtime searches for a text

Console.WriteLine($"always the same object: {ReferenceEquals(fromName, fromObject)}, {ReferenceEquals(fromName, fromText)}");
Console.WriteLine($"the variable is a {nameof(Publication)}, the object is a {fromObject}");
Console.WriteLine($"exactly a Publication: {something.GetType() == typeof(Publication)}, is a Publication: {something is Publication}");

// Searching with a text can fail
Console.WriteLine($"book, in lower case: {Type.GetType("book")?.Name ?? "not found"}");
Console.WriteLine($"DateOnly: {Type.GetType("DateOnly")?.Name ?? "not found"}, System.DateOnly: {Type.GetType("System.DateOnly")?.Name ?? "not found"}");
Console.WriteLine($"System.Uri: {Type.GetType("System.Uri")?.Name ?? "not found"}, with its assembly: {Type.GetType("System.Uri, System.Runtime")?.Name ?? "not found"}");

// Values that are not what they seem
int? year = 1965;
Console.WriteLine($"int? with a value: {year.GetType()}, the type itself: {typeof(int?)}");
Console.WriteLine($"void is a type, too: {typeof(void)}");
string? nothing = null;
try
{
    Console.WriteLine(nothing!.GetType());
}
catch (NullReferenceException)
{
    Console.WriteLine("null has no type");
}

record Publication(string Title);
record Book(string Title, string Author) : Publication(Title);
