// Listing 11.11: nullable warnings treated as errors
#:property WarningsAsErrors=nullable
string? maybe = FindName("x");
Console.WriteLine(maybe.Length);                    // now error CS8602

static string? FindName(string prefix) => prefix == "a" ? "Ana" : null;
