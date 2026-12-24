// Listing 47.40: what the compiler says about reflection in a program for Native AOT (build only)
using System.Reflection;
using System.Text.Json;

object book = new Book("Dune");
PropertyInfo[] first = typeof(Book).GetProperties();           // fine: the compiler sees which class it is
PropertyInfo[] second = book.GetType().GetProperties();        // which class?
Type? third = Type.GetType("Book");                            // fine: a constant
Type? fourth = Type.GetType(Console.ReadLine()!);              // which name?
Type[] fifth = typeof(Book).Assembly.GetTypes();               // all of them?
Type sixth = typeof(List<>).MakeGenericType(typeof(Book));     // fine for a class
Type seventh = typeof(List<>).MakeGenericType(fourth!);
string eighth = JsonSerializer.Serialize(book);
Console.WriteLine($"{first.Length + second.Length + fifth.Length} {third} {sixth} {seventh} {eighth} {Show(typeof(Book))}");

static int Show(Type type) => type.GetMethods().Length;        // the parameter says nothing about its type

record Book(string Title);
