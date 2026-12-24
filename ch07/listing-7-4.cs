// Listing 7.4: the conditional operator ?:
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int items = 1;
Console.WriteLine($"{items} {(items == 1 ? "item" : "items")}");

int x = -7;
int abs = x >= 0 ? x : -x;
Console.WriteLine($"|{x}| = {abs}");

int score = 82;
string grade = score >= 90 ? "A"
             : score >= 75 ? "B"
             : score >= 50 ? "C"
             : "F";
Console.WriteLine($"{score} -> {grade} (?: groups from the right)");

var mixed = true ? 1 : 2.5;
Console.WriteLine($"true ? 1 : 2.5 has type {mixed.GetType().Name} and value {mixed}");

int? maybe = items > 5 ? items : null;
Console.WriteLine($"int? from ?: with null: {maybe?.ToString() ?? "null"}");

int calls = 0;
int Expensive() { calls++; return 100; }
int chosen = items > 0 ? 1 : Expensive();
Console.WriteLine($"chosen = {chosen}, Expensive was called {calls} times");

string label = "Total: " + (items > 0 ? "some" : "none");
Console.WriteLine(label);
