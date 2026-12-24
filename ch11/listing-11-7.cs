// Listing 11.7: the most common nullable warnings
string? maybe = FindName("x");
string a = null;                                    // CS8600
string b = maybe;                                   // CS8600
Console.WriteLine(maybe.Length);                    // CS8602
Console.WriteLine(Shout(null));                     // CS8625
string? other = FindName("y");
Console.WriteLine(Shout(other));                    // CS8604
string? third = FindName("z");
string[] slots = new string[1];
slots[0] = third;                                   // CS8601
string?[] loose = ["a", null];
string[] strict = loose;                            // CS8619
int? count = null;
int n = count.Value;                                // CS8629
Console.WriteLine($"{a}{b}{strict.Length}{n}{Pick(true)}");

static string Shout(string text) => text.ToUpper();
static string? FindName(string prefix) => prefix == "a" ? "Ana" : null;
static string Pick(bool ok)
{
    string? result = ok ? "yes" : null;
    return result;                                  // CS8603
}
