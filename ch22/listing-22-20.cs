// Listing 22.20: switch expressions that cover every case
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Pet[] pets = [new Cat("Tom", Indoor: true), new Dog("Rex", 31.5), new Bird("Tweety", Sings: true)];
foreach (Pet pet in pets)
{
    Console.WriteLine($"{Name(pet),-7} {Food(pet),-14} {Kind(pet)}");
}

// One arm per case type: no discard is needed, and no warning is reported
static string Name(Pet pet) => pet switch
{
    Cat cat => cat.Name,
    Dog dog => dog.Name,
    Bird bird => bird.Name,
};

// A when clause refines a case; the arm without it still covers Dog
static string Food(Pet pet) => pet switch
{
    Dog dog when dog.Kilograms > 25 => "large kibble",
    Dog => "small kibble",
    Cat => "fish",
    Bird => "seeds",
};

// An arm for an interface that every case type implements covers them all
static string Kind(Pet pet) => pet switch
{
    IIndoor indoor when indoor.LivesInside => "indoor animal",
    IAnimal => "animal",
};

union Pet(Cat, Dog, Bird);

interface IAnimal { string Name { get; } }
interface IIndoor : IAnimal { bool LivesInside { get; } }
record class Cat(string Name, bool Indoor) : IIndoor { public bool LivesInside => Indoor; }
record class Dog(string Name, double Kilograms) : IAnimal;
record class Bird(string Name, bool Sings) : IIndoor { public bool LivesInside => true; }
