// Listing 22.6: the values of a union that nobody assigned
Pet declared = default;
Pet constructed = new Pet();           // the parameterless constructor of every struct
Pet[] kennel = new Pet[3];
kennel[1] = new Dog("Rex", "Labrador");

Console.WriteLine($"default:   Value is null: {declared.Value is null}");
Console.WriteLine($"new Pet(): Value is null: {constructed.Value is null}");
for (int i = 0; i < kennel.Length; i++)
{
    Console.WriteLine($"kennel[{i}]: {kennel[i].Value?.ToString() ?? "(empty)"}");
}

Cat? stray = null;
Pet fromNull = stray!;                 // the constructor accepts the null anyway
Console.WriteLine($"from a null Cat: Value is null: {fromNull.Value is null}");

union Pet(Cat, Dog, Bird);

record class Cat(string Name);
record class Dog(string Name, string Breed);
record class Bird(string Name);
