// Listing 4.9: default values
Console.WriteLine($"default(int)     = {default(int)}");
Console.WriteLine($"default(double)  = {default(double)}");
Console.WriteLine($"default(bool)    = {default(bool)}");
Console.WriteLine($"default(char)    = {(int)default(char)} (the character with code 0)");
string? text = default;
Console.WriteLine($"default(string)  is null: {text is null}");

int[] scores = new int[3];
string[] names = new string[2];
Console.WriteLine($"new int[3]       = [{string.Join(", ", scores)}]");
Console.WriteLine($"new string[2][0] is null: {names[0] is null}");

int total = default;              // the default literal: the type comes from the left
Console.WriteLine($"total            = {total}");
