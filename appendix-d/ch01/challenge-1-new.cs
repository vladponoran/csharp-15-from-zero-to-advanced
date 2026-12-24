// Challenge 1 (solution, C# 15 style): adding a spider
List<Animal> animals = [new Cat("Cat"), new Bird("Parrot"), new Dog("Dog"), new Spider("Spider")];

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
    Spider s => s.Name,
};

static int Legs(Animal animal) => animal switch
{
    Bird => 2,
    Cat or Dog => 4,
    Spider => 8,
};

record Cat(string Name);
record Dog(string Name);
record Bird(string Name);
record Spider(string Name);
union Animal(Cat, Dog, Bird, Spider);
