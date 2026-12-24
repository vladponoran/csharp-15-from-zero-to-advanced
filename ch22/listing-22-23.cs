// Listing 22.23: adding a case type to a union that is already in use
Pet[] pets = [new Cat("Tom"), new Fish("Nemo")];
foreach (Pet pet in pets)
{
    Console.WriteLine($"{Name(pet)}: needs a walk: {NeedsWalk(pet)}");
    switch (pet)                                    // a switch statement is never checked
    {
        case Cat cat:
            Console.WriteLine($"  statement: a cat called {cat.Name}");
            break;
        case Dog dog:
            Console.WriteLine($"  statement: a dog called {dog.Name}");
            break;
    }
    try
    {
        Console.WriteLine($"  cost per month: {MonthlyCost(pet)}");
    }
    catch (System.Runtime.CompilerServices.SwitchExpressionException)
    {
        Console.WriteLine("  cost per month: SwitchExpressionException");
    }
}

static string Name(Pet pet) => pet switch           // updated when Fish was added
{
    Cat cat => cat.Name,
    Dog dog => dog.Name,
    Fish fish => fish.Name,
};

static bool NeedsWalk(Pet pet) => pet switch        // the discard hides the new case
{
    Dog => true,
    _ => false,
};

static int MonthlyCost(Pet pet) => pet switch       // CS8509: Fish is not covered
{
    Cat => 40,
    Dog => 60,
    null => 0,
};

union Pet(Cat, Dog, Fish);                          // Fish is new in this version

record class Cat(string Name);
record class Dog(string Name);
record class Fish(string Name);
