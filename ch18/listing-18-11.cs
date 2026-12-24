// Listing 18.11: what the compiler refuses in explicit implementations
interface ILendable
{
    int MaxDays { get; }
    void Lend(string borrower);
}

interface IPrintable
{
    void Print();
}

class Book : ILendable
{
    public void ILendable.Lend(string borrower) { }     // no access modifier is allowed
    virtual int ILendable.MaxDays => 14;                // nor virtual, abstract or override
    void IPrintable.Print() { }                         // Book does not implement IPrintable
    void ILendable.Return() { }                         // ILendable has no member Return
}

class Dvd : ILendable
{
    public void Lend(string borrower) { }
    int ILendable.MaxDays { get => 7; set { } }         // adds a set accessor
}

class Map : ILendable
{
    public int MaxDays => 3;
    void ILendable.Lend(string borrower) { }
    void ILendable.Lend(string who) { }                 // the same member twice
}
