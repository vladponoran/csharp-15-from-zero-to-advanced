// Listing 20.17: what record structs do not allow (this file does not compile)
record struct Base(int Id);

record struct Derived(int Id, string Name) : Base(Id);    // structs cannot derive

sealed record struct Sealed(int Id);              // structs are always sealed

readonly record struct Counter(int Start)
{
    public int Current { get; set; } = Start;     // a readonly struct cannot have set
}

record struct Pair(int A, int B)
{
    protected int Extra;                          // no protected members in a struct
}
