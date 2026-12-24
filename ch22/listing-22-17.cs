// Listing 22.17: user-defined conversions and union conversions
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Temperature reading = 21.5;                 // the union conversion: Value is a double
Temperature parsed = "18.0 C";              // a user-defined implicit conversion from string
Temperature measured = (Temperature)30.0;   // the cast selects the explicit operator
Console.WriteLine($"21.5:             {reading.Value} ({reading.Value?.GetType().Name})");
Console.WriteLine($"\"18.0 C\":         {parsed.Value}");
Console.WriteLine($"(Temperature)30.0: {measured.Value}");

Pet pet = new Cat("Tom");                   // a user-defined operator replaces the union conversion
Console.WriteLine($"new Cat(\"Tom\") became {pet.Value}");

union Temperature(Celsius, double)
{
    public static implicit operator Temperature(string text) =>
        new Celsius(double.Parse(text.Split(' ')[0]));

    public static explicit operator Temperature(double degrees) => new Celsius(degrees);
}

union Pet(Cat, Dog)
{
    // Allowed, but a bad idea: every Cat now turns into a Dog
    public static implicit operator Pet(Cat cat) => new Pet(new Dog(cat.Name));
}

record class Celsius(double Degrees);
record class Cat(string Name);
record class Dog(string Name);
