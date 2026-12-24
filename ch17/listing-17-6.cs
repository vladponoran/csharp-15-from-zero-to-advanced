// Listing 17.6: What the compiler refuses when overriding (build only)
class Item
{
    public string Code() => "I-1";
    public virtual string Describe() => "item";
    public virtual object Clone() => this;
    public virtual int LoanDays { get; set; } = 14;
    public virtual string Shelf { get; } = "A";
    protected virtual void Log(string text) { }

    private virtual void Check() { }                    // CS0621
    public static virtual Item Create() => new Item();  // CS0112
    public virtual int count;                           // CS0106
}

class Book : Item
{
    public override string Code() => "B-1";                     // CS0506: Code is not virtual
    public sealed override string Describe() => "book";
    public override Book Clone() => this;                       // allowed: covariant return
    public override int LoanDays { get => 21; }                 // allowed: only one accessor
    public override string Shelf { get => "B"; set { } }        // CS0546: no set to override
    public override void Log(string text) { }                   // CS0507: protected became public
    public override void Archive() { }                          // CS0115: nothing to override
    public sealed void Reserve() { }                            // CS0238: sealed without override
}

class RareBook : Book
{
    public override string Describe() => "rare";                // CS0239: Describe is sealed in Book
    public override string Clone() => "copy";                   // CS0508: must return Book
}

class Dvd : Item
{
    public string Describe() => "dvd";                          // warning CS0114
}

sealed class Pamphlet : Item
{
    public virtual void Fold() { }                              // CS0549: virtual in a sealed class
    protected void Staple() { }                                 // warning CS0628: protected in a sealed class
}
