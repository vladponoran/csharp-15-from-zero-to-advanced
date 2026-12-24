// Listing 22.15: union conversions in overload resolution, and a cast that is not one
Console.WriteLine(Feed.Describe(new Dog("Rex")));   // Describe(Pet) or Describe(object)?
Console.WriteLine(Feed.Describe(new Cat("Tom")));   // Describe(Pet) or Describe(Cat)?
Console.WriteLine(Feed.Describe("Garfield"));       // only Describe(object) applies

object boxed = (Pet)new Dog("Rex");                 // a boxed Pet
Pet unboxed = (Pet)boxed;                           // unboxing: fine
Console.WriteLine($"unboxed: {unboxed.Value}");

object plainDog = new Dog("Fido");                  // a Dog, not a Pet
try
{
    Pet wrong = (Pet)plainDog;                      // unboxing again, not a union conversion
    Console.WriteLine(wrong.Value);
}
catch (InvalidCastException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static class Feed
{
    public static string Describe(Pet pet) => "Describe(Pet)";
    public static string Describe(Cat cat) => "Describe(Cat)";
    public static string Describe(object value) => "Describe(object)";
}

union Pet(Cat, Dog);

record class Cat(string Name);
record class Dog(string Name);
