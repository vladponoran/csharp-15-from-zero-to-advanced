#!/usr/bin/env dotnet
#:property PublishAot=false
// Exercise 47.1: the visiting card of a type
using System.Reflection;

Print(typeof(Shelf));
Print(typeof(TimeProvider));

static void Print(Type type)
{
    const BindingFlags Own = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    string parents = string.Join(", ", new[] { type.BaseType }.OfType<Type>().Concat(type.GetInterfaces()).Select(Name));       // an interface has no base type
    Console.WriteLine(parents == "" ? type.Name : $"{type.Name} : {parents}");
    foreach (ConstructorInfo constructor in type.GetConstructors())
    {
        Console.WriteLine($"  new({Parameters(constructor)})");
    }
    foreach (PropertyInfo property in type.GetProperties(Own))
    {
        string access = $"{(property.GetMethod is { IsPublic: true } ? "get; " : "")}{(property.SetMethod is { IsPublic: true } set ? IsInit(set) ? "init; " : "set; " : "")}";
        string name = property.GetIndexParameters() is [] ? property.Name : $"this[{string.Join(", ", property.GetIndexParameters().Select(p => $"{Name(p.ParameterType)} {p.Name}"))}]";
        Console.WriteLine($"  {(property.GetAccessors()[0].IsStatic ? "static " : "")}{Name(property.PropertyType)} {name} {{ {access}}}");
    }
    foreach (MethodInfo method in type.GetMethods(Own).Where(method => !method.IsSpecialName))
    {
        string overrides = method.GetBaseDefinition() != method ? "override " : "";
        Console.WriteLine($"  {(method.IsStatic ? "static " : "")}{overrides}{Name(method.ReturnType)} {method.Name}({Parameters(method)})");
    }
    foreach (EventInfo e in type.GetEvents(Own))
    {
        Console.WriteLine($"  event {Name(e.EventHandlerType!)} {e.Name}");
    }
}

// The setter of init is marked in the type of its result
static bool IsInit(MethodInfo setter) =>
    setter.ReturnParameter.GetRequiredCustomModifiers().Any(type => type.Name == "IsExternalInit");

static string Parameters(MethodBase method) => string.Join(", ", method.GetParameters().Select(p => $"{Name(p.ParameterType)} {p.Name}"));

static string Name(Type type) =>
    Nullable.GetUnderlyingType(type) is Type inner ? $"{Name(inner)}?"
    : type.IsGenericType ? $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(Name))}>"
    : type.Name;

class Shelf(string name) : IDisposable
{
    public string Name { get; init; } = name;
    public int? Floor { get; set; }
    public int Count { get; private set; }
    public static int Shelves => 1;
    public string this[int place] => $"{Name} {place}";
    public event EventHandler<int>? Filled;
    public void Add(int books) => Filled?.Invoke(this, Count += books);
    public void Dispose() { }
    public override string ToString() => Name;
}
