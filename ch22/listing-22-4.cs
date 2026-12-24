// Listing 22.4: what a union declaration produces
using System.Runtime.CompilerServices;

Pet rex = new Pet(new Dog("Rex", "Labrador"));   // a generated constructor, called directly
Pet tom = new Cat("Tom");                        // a constructor, through a conversion

Console.WriteLine($"rex.Value: {rex.Value}");
Console.WriteLine($"tom.Value: {tom.Value}");
Console.WriteLine($"rex.ToString(): {rex}");
Console.WriteLine($"type of rex.Value: {rex.Value?.GetType().Name}");

Console.WriteLine($"Pet is a value type: {typeof(Pet).IsValueType}");
Console.WriteLine($"Pet is sealed: {typeof(Pet).IsSealed}");
Console.WriteLine($"Pet implements IUnion: {typeof(IUnion).IsAssignableFrom(typeof(Pet))}");

IUnion asInterface = rex;                        // boxing, as for any struct
Console.WriteLine($"through IUnion: {asInterface.Value}");

Console.WriteLine("public constructors:");
foreach (var constructor in typeof(Pet).GetConstructors())
{
    Console.WriteLine($"  {constructor}");
}

union Pet(Cat, Dog, Bird);

record class Cat(string Name);
record class Dog(string Name, string Breed);
record class Bird(string Name);
