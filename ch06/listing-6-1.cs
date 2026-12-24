// Listing 6.1: strings are immutable
string original = "hello";
string upper = original.ToUpper();
Console.WriteLine($"original = {original}, upper = {upper}");

string greeting = original;
greeting += ", world";
Console.WriteLine($"original = {original}, greeting = {greeting}");

string a = "C# 15";
string b = "C# 15";
string c = new string(['C', '#', ' ', '1', '5']);
Console.WriteLine($"a == c: {a == c}");
Console.WriteLine($"a and b are the same object: {ReferenceEquals(a, b)}");
Console.WriteLine($"a and c are the same object: {ReferenceEquals(a, c)}");
Console.WriteLine($"c interned is a: {ReferenceEquals(string.Intern(c), a)}");

string trimmed = "text".Trim();
Console.WriteLine($"Trim with nothing to trim returns the same object: {ReferenceEquals(trimmed, "text")}");

const string Language = "C#";
const string Full = Language + " " + "15";
Console.WriteLine($"constant concatenation is interned: {ReferenceEquals(Full, a)}");
string version = "15";
string runtime = Language + " " + version;
Console.WriteLine($"run-time concatenation is interned: {ReferenceEquals(runtime, a)}, IsInterned: {string.IsInterned(runtime) is not null}");
