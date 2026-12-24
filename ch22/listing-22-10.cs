// Listing 22.10: declarations the compiler refuses (build only)
Pet pet = new Cat("Tom");

union WithField(Cat, Dog) { int visits; }                     // CS9373: instance field
union WithAuto(Cat, Dog) { public int Visits { get; set; } }   // CS9373: auto-property
union WithEvent(Cat, Dog) { public event Action? Changed; }    // CS9373: field-like event
union WithValue(Cat, Dog) { public object? Value => null; }    // CS0102: Value is generated
union WithConstructor(Cat, Dog)
{
    public WithConstructor(string name) : this(new Cat(name)) { } // CS9374
}
union Twice(Cat, Cat);                                         // CS0111: two Twice(Cat)
union WithSpan(Cat, Span<int>);                                // CS9371: Span is not an object
static union Static(Cat, Dog);                                 // CS0106
abstract union Abstract(Cat, Dog);                             // CS0106
sealed union Sealed(Cat, Dog);                                 // CS0106: sealed already
ref union Ref(Cat, Dog);                                       // CS0106
union Derived(Cat, Dog) : Animal;                              // CS0527: interfaces only
class Kennel : Pet { }                                         // CS0509: a sealed struct

union Pet(Cat, Dog);
class Animal { }
record class Cat(string Name);
record class Dog(string Name);
