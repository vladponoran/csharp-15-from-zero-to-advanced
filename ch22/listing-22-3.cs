// Listing 22.3: the same pets as a union type
Pet tom = new Cat("Tom");                    // a Cat converts to Pet
Pet rex = new Dog("Rex", "Labrador");        // and so does a Dog
Pet tweety = new Bird("Tweety");

Console.WriteLine(Describe(tom));
Console.WriteLine(Describe(rex));
Console.WriteLine(Describe(tweety));
Console.WriteLine(Describe(new Cat("Felix")));   // converted at the call

static string Describe(Pet pet) => pet switch
{
    Cat cat => $"a cat called {cat.Name}",
    Dog dog => $"a dog called {dog.Name}, a {dog.Breed}",
    Bird bird => $"a bird called {bird.Name}",
};

union Pet(Cat, Dog, Bird);

record class Cat(string Name);
record class Dog(string Name, string Breed);
record class Bird(string Name);
