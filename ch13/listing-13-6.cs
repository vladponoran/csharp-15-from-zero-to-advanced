// Listing 13.6: what the compiler refuses or warns about in fields and instance members
Console.WriteLine(Sample.Total);                    // CS0120: Total belongs to an object, not to the class
Console.WriteLine(this);                            // CS0026: top-level code runs in a static method
new Sample().Show(null);                            // CS0121: null fits both overloads equally well

class Sample
{
    public int Total;
    private readonly int limit = 10;
    private int unused;                             // CS0169: never used
    private string? neverAssigned;                  // CS0649: never assigned

    public void Reset()
    {
        limit = 20;                                 // CS0191: readonly outside a constructor
        int Total = 5;                              // allowed: a local variable that hides the field
        Console.WriteLine(Total + this.Total + neverAssigned?.Length);
    }

    public void Show(string? text) { }

    public void Show(Sample? other) { }
}
