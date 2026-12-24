// Listing 22.1: a parameter of type object accepts too much
object[] values =
    [new Cat("Tom"), new Dog("Rex", "Labrador"), new Bird("Tweety"), "Garfield", 42];

foreach (object value in values)
{
    try
    {
        Console.WriteLine(Describe(value));
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"error: {e.Message}");
    }
}

static string Describe(object pet)
{
    if (pet is Cat cat) return $"a cat called {cat.Name}";
    if (pet is Dog dog) return $"a dog called {dog.Name}, a {dog.Breed}";
    // Bird was forgotten, and nothing reminds us
    throw new ArgumentException($"not a pet: {pet}", nameof(pet));
}

record class Cat(string Name);
record class Dog(string Name, string Breed);
record class Bird(string Name);
