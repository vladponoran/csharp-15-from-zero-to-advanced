// Listing 22.11: constructors that delegate, and one that does not (build only)
Pet pet = new Cat("Tom");

union Pet(Cat, Dog)
{
    private Pet(int age) : this(new Cat("kitten")) { }      // allowed: not public
    public Pet(string name, string breed) : this(new Dog(name)) { } // allowed
    public Pet(string name, int age) : this(age) { }        // allowed: indirectly
    public Pet(string name, bool young) { }                 // CS9375: no this(...)
}

record class Cat(string Name);
record class Dog(string Name);
