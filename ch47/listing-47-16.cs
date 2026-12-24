#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.16: creating objects
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.WriteLine(Activator.CreateInstance(typeof(Shelf)));
Console.WriteLine(Activator.CreateInstance<Shelf>());
Console.WriteLine(Activator.CreateInstance(typeof(Shelf), "poetry", 3));
Console.WriteLine($"a struct: {Activator.CreateInstance(typeof(DateOnly))}");

ConstructorInfo constructor = typeof(Shelf).GetConstructor([typeof(string), typeof(int)])!;
Console.WriteLine(constructor.Invoke(["novels", 5]));

Try(typeof(Book));                                             // no constructor without parameters
Try(typeof(Stream));                                           // abstract
Try(typeof(ICloneable));
Try(typeof(Broken));

// Without any constructor: only for special tools
var empty = (Shelf)RuntimeHelpers.GetUninitializedObject(typeof(Shelf));
Console.WriteLine($"without a constructor: {empty}");

static void Try(Type type)
{
    try
    {
        Activator.CreateInstance(type);
    }
    catch (Exception e)
    {
        Console.WriteLine($"{type.Name}: {e.GetType().Name}: {e.Message}{(e.InnerException is null ? "" : $" ({e.InnerException.Message})")}");
    }
}

class Shelf(string name, int places)
{
    private readonly int floor = 1;
    public Shelf() : this("general", 10) { }
    public override string ToString() => $"shelf '{name}' with {places} places on floor {floor}";
}

class Book(string title) { public string Title => title; }

class Broken { public Broken() => throw new InvalidOperationException("the shelf is broken"); }
