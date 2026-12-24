// Listing 3.8: namespaces, using directives and aliases
using System.Text;
using static System.Math;
using Stopwatch = System.Diagnostics.Stopwatch;

System.Console.WriteLine("Fully qualified name: System.Console");

StringBuilder builder = new();
builder.Append("Built with ");
builder.Append(nameof(StringBuilder));
Console.WriteLine(builder.ToString());

Console.WriteLine($"Max(3, 7) = {Max(3, 7)}, Abs(-12) = {Abs(-12)}, Pow(2, 10) = {Pow(2, 10)}");

Stopwatch watch = Stopwatch.StartNew();
Console.WriteLine($"Stopwatch type: {watch.GetType().FullName}");
