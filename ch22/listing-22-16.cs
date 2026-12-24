// Listing 22.16: case types that overlap, and a union inside a union
Animal generic = new Dog("Rex");          // static type Animal, run-time type Dog
Zoo fromAnimal = generic;                 // calls Zoo(Animal): the static type decides
Zoo fromDog = new Dog("Fido");            // calls Zoo(Dog): the better match
Console.WriteLine($"fromAnimal holds {fromAnimal.Value}, is Dog: {fromAnimal is Dog}");
Console.WriteLine($"fromDog holds {fromDog.Value}, is Animal: {fromDog is Animal}");

Key byText = "ISBN-0441013597";           // string is IComparable, but the string case wins
Key byNumber = 42;                        // only IComparable accepts an int: boxed
Console.WriteLine($"type of byText.Value: {byText.Value?.GetType().Name}");
Console.WriteLine($"type of byNumber.Value: {byNumber.Value?.GetType().Name}");

Habitat inside = (Pet)new Cat("Tom");     // first to Pet, then to Habitat
Console.WriteLine($"inside.Value: {inside.Value}");
Console.WriteLine($"inside is Pet: {inside is Pet}");
if (inside is Pet pet && pet is Cat cat)
{
    Console.WriteLine($"a cat inside a pet inside a habitat: {cat.Name}");
}

union Zoo(Animal, Dog);
union Key(IComparable, string);
union Pet(Cat, Dog);
union Habitat(Pet, Fish);

record class Animal(string Name);
record class Dog(string Name) : Animal(Name);
record class Cat(string Name) : Animal(Name);
record class Fish(string Name) : Animal(Name);
