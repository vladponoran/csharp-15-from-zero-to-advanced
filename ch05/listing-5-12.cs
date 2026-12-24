// Listing 5.12: precedence and associativity
Console.WriteLine($"2 + 3 * 4   = {2 + 3 * 4}");
Console.WriteLine($"(2 + 3) * 4 = {(2 + 3) * 4}");
Console.WriteLine($"10 - 4 - 3  = {10 - 4 - 3}");
Console.WriteLine($"10 - (4 - 3) = {10 - (4 - 3)}");
Console.WriteLine($"100 / 10 / 5 = {100 / 10 / 5}");
Console.WriteLine($"2 * 7 % 4   = {2 * 7 % 4}");
Console.WriteLine($"-2 * -3     = {-2 * -3}");

int x, y, z;
x = y = z = 7;
Console.WriteLine($"x = y = z = 7 -> {x}, {y}, {z}");

bool result = 1 + 2 > 2 && 10 % 3 == 1 || false;
Console.WriteLine($"1 + 2 > 2 && 10 % 3 == 1 || false = {result}");

Console.WriteLine($"1 << 2 + 1  = {1 << 2 + 1}");
Console.WriteLine($"(1 << 2) + 1 = {(1 << 2) + 1}");

int calls = 0;
int value = Next() * 10 + Next();
Console.WriteLine($"Next() * 10 + Next() = {value}");

int Next() => ++calls;
