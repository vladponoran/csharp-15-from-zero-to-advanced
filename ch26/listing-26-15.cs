// Listing 26.15: the non-generic collections of .NET 1.0
using System.Collections;

var list = new ArrayList();                          // holds object: every int is boxed
list.Add(1965);
list.Add("Dune");                                    // nothing stops a string in a list of years
int first = (int)list[0]!;                           // a cast on every read
Console.WriteLine($"ArrayList: Count {list.Count}, first {first}");

try
{
    int second = (int)list[1]!;
}
catch (InvalidCastException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

var table = new Hashtable { ["Dune"] = 1965 };
Console.WriteLine($"Hashtable: missing key gives {(table["Emma"] is null ? "null" : "a value")}, not an exception");

var error = new InvalidOperationException("The book is already on loan.");
error.Data["isbn"] = "978-0441013593";               // Exception.Data is an IDictionary
error.Data["reader"] = 7;
foreach (DictionaryEntry entry in error.Data)
{
    Console.WriteLine($"Data: {entry.Key} = {entry.Value}");
}
