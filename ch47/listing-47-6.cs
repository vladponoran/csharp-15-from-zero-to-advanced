#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.6: how types are related
using System.Reflection;
using System.Runtime.CompilerServices;

object thing = new Book("978-0441013593", "Dune");
Console.WriteLine($"is:                  {thing is Publication}");
Console.WriteLine($"IsInstanceOfType:    {typeof(Publication).IsInstanceOfType(thing)}");
Console.WriteLine($"IsAssignableTo:      {typeof(Book).IsAssignableTo(typeof(Publication))}");
Console.WriteLine($"IsAssignableFrom:    {typeof(Publication).IsAssignableFrom(typeof(Book))}");
Console.WriteLine($"IsSubclassOf itself: {typeof(Book).IsSubclassOf(typeof(Book))}, assignable to itself: {typeof(Book).IsAssignableTo(typeof(Book))}");
Console.WriteLine($"strings as objects:  {typeof(IEnumerable<string>).IsAssignableTo(typeof(IEnumerable<object>))}, int as long: {typeof(int).IsAssignableTo(typeof(long))}");

// Which IHasKey<...> is it? The definition without arguments has to be compared
Console.WriteLine($"IHasKey<>:           {typeof(Book).IsAssignableTo(typeof(IHasKey<>))}");
foreach (Type contract in typeof(Book).GetInterfaces())
{
    if (contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IHasKey<>))
    {
        Console.WriteLine($"  the key of a book is a {contract.GetGenericArguments()[0].Name}");
    }
}

// Downwards: a class does not know who is derived from it, so all the types have to be asked. A closed one knows it
Type[] derived = [.. typeof(Publication).Assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(Publication)))];
Console.WriteLine($"derived, searched:   {string.Join<Type>(", ", derived)}");
Type[] known = typeof(Publication).GetCustomAttribute<IsClosedTypeAttribute>()?.DerivedTypes ?? [];
Console.WriteLine($"derived, recorded:   {string.Join<Type>(", ", known)}");

interface IHasKey<T> { T Key { get; } }
closed record Publication(string Title);
sealed record Book(string Isbn, string Title) : Publication(Title), IHasKey<string> { public string Key => Isbn; }
sealed record Magazine(string Issn, string Title) : Publication(Title);
