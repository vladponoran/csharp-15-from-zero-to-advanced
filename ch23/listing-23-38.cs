// Listing 23.38: extension members are chosen by the static type
Animal rex = new Dog("Rex");
Dog sameDog = (Dog)rex;

Console.WriteLine($"through Animal: {rex.Sound()}, {rex.Describe()}");
Console.WriteLine($"through Dog:    {sameDog.Sound()}, {sameDog.Describe()}");

class Animal(string name)
{
    public string Name => name;
    public virtual string Describe() => $"{name}, an animal";
}

class Dog(string name) : Animal(name)
{
    public override string Describe() => $"{Name}, a dog";       // virtual: run-time type
}

static class AnimalExtensions
{
    extension(Animal animal) { public string Sound() => "some sound"; }   // static type Animal
    extension(Dog dog) { public string Sound() => "woof"; }               // static type Dog
}
