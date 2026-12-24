// Listing 22.13: where union conversions happen
Pet assigned = new Cat("Tom");                              // assignment
Console.WriteLine(Name(new Dog("Rex", "Labrador")));       // argument
Console.WriteLine(Name(Adopt()));                           // return value
Pet[] kennel = [new Cat("Felix"), new Bird("Tweety")];      // collection expression
Console.WriteLine($"kennel: {Name(kennel[0])}, {Name(kennel[1])}");

bool likesBirds = true;
Pet chosen = likesBirds ? new Bird("Polly") : new Cat("Tom"); // each branch converts
Console.WriteLine($"chosen: {Name(chosen)}");

Pet? maybe = new Dog("Fido", "Beagle");                     // to a nullable union
Pet? nothing = null;
Console.WriteLine($"maybe: {maybe.HasValue}, nothing: {nothing.HasValue}");

Pet created = new Pet(new Cat("Tom"));                      // the constructor, written out
Console.WriteLine($"created: {Name(created)}, assigned: {Name(assigned)}");

static Pet Adopt() => new Bird("Kiwi");

static string Name(Pet pet) => pet switch
{
    Cat cat => cat.Name,
    Dog dog => dog.Name,
    Bird bird => bird.Name,
    null => "(none)",
};

union Pet(Cat, Dog, Bird);

record class Cat(string Name);
record class Dog(string Name, string Breed);
record class Bird(string Name);
