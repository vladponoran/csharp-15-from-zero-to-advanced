// Listing 16.25: mistakes when overriding the members of object
Console.WriteLine(new Book());

class Book
{
    public string ToString() => "Book";             // CS0114 (warning): hides object.ToString
}

class Dvd
{
    public override string ToString(string format) => format;  // CS0115: object has no such method
    public override Type GetType() => typeof(Dvd);              // CS0506: GetType is not virtual
}

class Magazine
{
    public override bool Equals(object? obj) => false;         // CS0659 (warning): no GetHashCode
}

class Map
{
    public override bool Equals(object obj) => false;          // CS8765 (warning): obj must be object?
    public override int GetHashCode() => 0;
}

class Pamphlet
{
    protected override string ToString() => "";    // CS0507: an override keeps the access of the original
}

class Poster
{
    public override object GetHashCode() => 0;      // CS0508: an override keeps the return type
}
