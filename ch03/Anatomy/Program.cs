// Listing 3.12: Program.cs, using the Greeter class and the global usings
using Anatomy.Greetings;

Greeter greeter = new();
Console.WriteLine(greeter.Greet("Ana"));
Console.WriteLine(greeter.Shout("Ana"));
Console.WriteLine($"Max(4, 9) = {Max(4, 9)}");
