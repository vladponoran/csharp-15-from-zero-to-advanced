// Listing 1.9: the same program in C# 15 (2026)
List<Animal> animals = [new Cat("Cat"), new Bird("Parrot"), new Dog("Dog")];

foreach (Animal animal in animals)
{
    Console.WriteLine($"{Name(animal)} has {Legs(animal)} legs");
}
Console.WriteLine($"Total legs: {animals.Sum(Legs)}");

static string Name(Animal animal) => animal switch
{
    Cat c => c.Name,
    Dog d => d.Name,
    Bird b => b.Name,
};

static int Legs(Animal animal) => animal switch
{
    Bird => 2,
    Cat or Dog => 4,
};

record Cat(string Name);
record Dog(string Name);
record Bird(string Name);
union Animal(Cat, Dog, Bird);
