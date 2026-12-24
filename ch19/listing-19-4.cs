// Listing 19.4: what a struct declaration cannot contain
struct Labelled : Label { }                       // a struct cannot have a base class

class Special : Money { }                         // nor be a base class

struct Money
{
    protected decimal amount;                     // no protected members
    public virtual string Describe() => "money";  // no virtual members
    ~Money() { }                                  // no finalizer
}

struct Node
{
    public int Value;
    public Node Next;                             // a struct cannot contain itself
}

struct Hidden
{
    private Hidden() { }                          // the parameterless constructor must be public
}

struct Defaults
{
    public int Size = 10;                         // an initializer needs a declared constructor
}

abstract struct Shape { }                         // a struct is never abstract
sealed struct Coin { }                            // ... and always sealed already
static struct Tools { }                           // ... and never static

class Label { }
