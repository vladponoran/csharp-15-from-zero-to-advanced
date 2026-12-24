// Listing 14.20: names: a parameter and a member with the same name, and a property named like its type
Person ana = new Person("ana", 30);
Console.WriteLine(ana.Describe());

Pen pen = new Pen();
Console.WriteLine(pen.Describe());
pen.Color = new Color("red");                       // Color the property, Color the type
Console.WriteLine(pen.Describe());

class Person(string name, int age)
{
    private readonly string name = name.ToUpperInvariant();  // initializer: name is the parameter

    public int Age { get; } = age;

    public string Describe() => $"{name}, {Age}";   // member body: name is the field
}

class Color(string name)
{
    public string Name { get; } = name;
}

class Pen
{
    public Color Color { get; set; } = new Color("blue");   // a property named like its type

    public string Describe() => $"pen, color {Color.Name}";
}
