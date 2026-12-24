// Listing 4.8: constants and numeric literals
const int DaysInWeek = 7;
const double Pi = 3.141592653589793;
const string Greeting = "Hello";

int million = 1_000_000;
int hex = 0xFF;
int binary = 0b1010_1010;
long population = 8_100_000_000L;
uint flags = 0x8000_0000u;
float ratio = 0.5f;
decimal price = 19.99m;

Console.WriteLine($"{Greeting}! A week has {DaysInWeek} days, or {DaysInWeek * 24} hours.");
Console.WriteLine($"Pi rounded to an integer: {(int)Math.Round(Pi)}");
Console.WriteLine($"million = {million}, hex = {hex}, binary = {binary}");
Console.WriteLine($"population = {population}, flags = {flags}");
Console.WriteLine($"hex 255 back to hex: 0x{hex:X}, binary 170 back to binary: 0b{binary:B8}");
Console.WriteLine($"Types: {population.GetType().Name}, {flags.GetType().Name}, {ratio.GetType().Name}, {price.GetType().Name}, {(1.5).GetType().Name}");
