// Listing 11.9: var with nullable reference types, and #pragma warning
var name = "Ada";                                   // var gives string?, with the state "not null"
Console.WriteLine(name.Length);                     // no warning: the value is known
name = null;                                        // allowed: the declared type is string?
Console.WriteLine(name.Length);                     // CS8602: now it may be null

string? city = FindCity("x");
#pragma warning disable CS8602                      // switches the warning off from here...
Console.WriteLine(city.Length);                     // no warning, and still a possible crash
#pragma warning restore CS8602                      // ...to here
string? country = FindCity("y");
Console.WriteLine(country.Length);                  // CS8602 again

var count = true ? 1 : null;                        // error CS0173: no type for var

static string? FindCity(string prefix) => prefix == "a" ? "Arad" : null;
