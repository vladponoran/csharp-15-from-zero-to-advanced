// Listing 3.15: reading from the keyboard
Console.Write("What is your name? ");
string? name = Console.ReadLine();

Console.Write("How old are you? ");
string? ageText = Console.ReadLine();
int age = int.Parse(ageText ?? "0");

Console.WriteLine($"Hello, {name}! Next year you will be {age + 1}.");
