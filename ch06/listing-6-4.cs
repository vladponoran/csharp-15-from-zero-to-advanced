// Listing 6.4: concatenation, composite formatting and interpolation
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string name = "Ana";
int items = 3;
decimal total = 59.97m;

string s1 = "Hello, " + name + "! You bought " + items + " items for " + total + ".";
string s2 = string.Concat("Hello, ", name, "!");
string s3 = string.Format("Hello, {0}! You bought {1} items for {2}.", name, items, total);
string s4 = $"Hello, {name}! You bought {items} items for {total}.";

Console.WriteLine(s1);
Console.WriteLine(s2);
Console.WriteLine(s3);
Console.WriteLine(s4);

Console.WriteLine(string.Format("{0} {0} {1}", "again", "and once"));
Console.WriteLine($"Braces are doubled: {{name}} prints the text, {name} the value");
Console.WriteLine($"An expression: {items * 2}, a method call: {name.ToUpper()}, a condition: {(items > 2 ? "many" : "few")}");

const string Product = "C#";
const string Title = $"{Product} in depth";
Console.WriteLine(Title);
