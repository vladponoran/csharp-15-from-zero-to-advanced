// Listing 17.17: Warnings and errors about hiding (build only)
class Item
{
    private string secret = "x";
    public string Title { get; } = "";
    public int Year;
    public virtual string Describe() => "item";
    public string Code() => "I-1";
}

class Book : Item
{
    public string Title { get; } = "";                  // warning CS0108: hides Item.Title
    public string Year() => "1965";                     // warning CS0108: a method hides a field
    public string Describe() => "book";                 // warning CS0114: hides a virtual method
    public new string Code(int copy) => "B-1";          // warning CS0109: an overload hides nothing
    public new string secret = "y";                     // warning CS0109: the private field is not visible
    public new void Archive() { }                       // warning CS0109: nothing to hide
}

class Dvd : Item
{
    public new override string Describe() => "dvd";     // CS0113: new and override together
}
