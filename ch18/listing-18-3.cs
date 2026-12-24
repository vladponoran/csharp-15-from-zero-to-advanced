// Listing 18.3: what the compiler refuses in interfaces and in the classes that implement them
interface ILendable
{
    string Name { get; }
    int MaxDays { get; }
    void Lend(string borrower);

    string borrower;                            // a field: state belongs to the classes
    ILendable() { }                             // a constructor: interfaces are never instantiated
    int Renewals { get; set; } = 0;             // an initializer would need a field
}

class Book : ILendable
{
    public string Name => "Dune";
    public int Renewals { get; set; }
    public long MaxDays => 14;                  // the type must match exactly
    void Lend(string borrower) { }              // the implementation must be public
}

class Dvd : ILendable                           // forgets Lend
{
    public string Name => "Arrival";
    public int Renewals { get; set; }
    public int MaxDays => 7;
}

abstract class Equipment : ILendable            // an abstract class may leave members abstract
{
    public abstract string Name { get; }
    public int MaxDays => 3;
    public int Renewals { get; set; }
    public abstract void Lend(string borrower);
}
