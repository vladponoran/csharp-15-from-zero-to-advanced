// Listing 22.21: switch expressions that miss a case
Pet[] pets = [new Cat("Tom"), new Dog("Rex", 31.5), new Bird("Tweety")];
foreach (Pet pet in pets)
{
    try
    {
        Console.WriteLine($"{Sound(pet)} / {Walk(pet)}");
    }
    catch (System.Runtime.CompilerServices.SwitchExpressionException e)
    {
        Console.WriteLine($"{e.GetType().Name}: {e.UnmatchedValue}");
    }
}

static string Sound(Pet pet) => pet switch        // CS8509: Bird is not covered
{
    Cat => "meow",
    Dog => "woof",
};

static string Walk(Pet pet) => pet switch         // CS8846: Dog is covered only by a when
{
    Dog dog when dog.Kilograms > 25 => "long walk",
    Cat => "no walk",
    Bird => "no walk",
};

union Pet(Cat, Dog, Bird);

record class Cat(string Name);
record class Dog(string Name, double Kilograms);
record class Bird(string Name);
