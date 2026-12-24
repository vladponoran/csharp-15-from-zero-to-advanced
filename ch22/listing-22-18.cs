// Listing 22.18: patterns look inside the union
Pet pet = new Dog("Rex", "Labrador");
Pet nothing = default;

Console.WriteLine($"pet is Dog:          {pet is Dog}");
Console.WriteLine($"pet is Dog or Cat:   {pet is Dog or Cat}");
Console.WriteLine($"pet is Cat:          {pet is Cat}");
Console.WriteLine($"pet is IAnimal:      {pet is IAnimal}");
Console.WriteLine($"pet is object:       {pet is object}");
Console.WriteLine($"pet is not null:     {pet is not null}");
Console.WriteLine($"nothing is null:     {nothing is null}");
Console.WriteLine($"nothing is object:   {nothing is object}");
Console.WriteLine($"nothing is {{ }}:      {nothing is { }}");

if (pet is Dog dog)                         // a declaration pattern: dog is the Dog inside
{
    Console.WriteLine($"the dog inside: {dog.Name}, a {dog.Breed}");
}
if (pet is var whole)                       // var captures the union itself
{
    Console.WriteLine($"var captured a {whole.GetType().Name} holding {whole.Value}");
}

Score high = 97, low = -3, text = "absent";
foreach (Score score in new Score[] { high, low, text })
{
    string verdict = score switch
    {
        >= 90 => "excellent",              // a relational pattern on the int inside
        < 0 => "invalid",
        int n => $"{n} points",
        "absent" => "did not take the test", // a constant pattern on the string inside
        string other => other,
    };
    Console.WriteLine($"{score.Value,-7} -> {verdict}");
}

union Pet(Cat, Dog, Bird);
union Score(int, string);

interface IAnimal { string Name { get; } }
record class Cat(string Name) : IAnimal;
record class Dog(string Name, string Breed) : IAnimal;
record class Bird(string Name) : IAnimal;
