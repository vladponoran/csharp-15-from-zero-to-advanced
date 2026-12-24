// Listing 22.2: a hand-made tagged value, before C# 15
Pet tom = Pet.FromCat(new Cat("Tom"));
Pet rex = Pet.FromDog(new Dog("Rex", "Labrador"));
Pet nothing = default;
Console.WriteLine(Describe(tom));
Console.WriteLine(Describe(rex));
Console.WriteLine(Describe(nothing));

// Nothing stops a value with the wrong combination of tag and fields
Pet broken = new Pet { Kind = PetKind.Dog, Cat = new Cat("Felix") };
try
{
    Console.WriteLine(Describe(broken));
}
catch (NullReferenceException)
{
    Console.WriteLine("broken: the tag says Dog, but the Dog field is null");
}

static string Describe(Pet pet) => pet.Kind switch
{
    PetKind.Cat => $"a cat called {pet.Cat!.Name}",
    PetKind.Dog => $"a dog called {pet.Dog!.Name}",
    PetKind.Bird => $"a bird called {pet.Bird!.Name}",
    _ => "no pet",
};

enum PetKind { None, Cat, Dog, Bird }

struct Pet
{
    public PetKind Kind;          // says which of the fields below is meaningful
    public Cat? Cat;
    public Dog? Dog;
    public Bird? Bird;

    public static Pet FromCat(Cat cat) => new Pet { Kind = PetKind.Cat, Cat = cat };
    public static Pet FromDog(Dog dog) => new Pet { Kind = PetKind.Dog, Dog = dog };
    public static Pet FromBird(Bird bird) => new Pet { Kind = PetKind.Bird, Bird = bird };
}

record class Cat(string Name);
record class Dog(string Name, string Breed);
record class Bird(string Name);
