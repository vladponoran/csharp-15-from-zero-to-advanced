// Listing 25.10: constraints in the compiled program
using System.Reflection;

Describe(typeof(Nullable<>));
Describe(typeof(Catalog<,>));
Describe(typeof(IComparable<>));

Type shelf = typeof(Catalog<,>).MakeGenericType(typeof(int), typeof(Card));
Console.WriteLine($"built: {shelf.Name} of {shelf.GetGenericArguments()[1].Name}");
try
{
    typeof(Catalog<,>).MakeGenericType(typeof(int), typeof(string));   // string has no parameterless constructor
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name}, inner {e.InnerException?.GetType().Name}:");
    Console.WriteLine($"  {e.InnerException?.Message}");
}

static void Describe(Type definition)
{
    foreach (Type parameter in definition.GetGenericArguments())
    {
        string types = string.Join<Type>(", ", parameter.GetGenericParameterConstraints());
        Console.WriteLine($"{definition.Name}, {parameter.Name}: {parameter.GenericParameterAttributes}" +
            (types.Length > 0 ? $"; types: {types}" : ""));
    }
}

class Catalog<TKey, TItem>
    where TKey : notnull, IEquatable<TKey>
    where TItem : class, new()
{
}

class Card { }
