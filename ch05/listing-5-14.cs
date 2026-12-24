// Listing 5.14: implicit and explicit conversions
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int count = 1_000;
long big = count;
double real = count;
Console.WriteLine($"int -> long: {big}, int -> double: {real}");

long huge = 5_000_000_000;
int cut = (int)huge;
Console.WriteLine($"(int)5000000000 = {cut}");

double price = 19.99;
int whole = (int)price;
int negativeWhole = (int)-19.99;
Console.WriteLine($"(int)19.99 = {whole}, (int)-19.99 = {negativeWhole}");

Console.WriteLine($"Math.Round(2.5) = {Math.Round(2.5)}, Math.Round(3.5) = {Math.Round(3.5)}");
Console.WriteLine($"Math.Round(2.5, MidpointRounding.AwayFromZero) = {Math.Round(2.5, MidpointRounding.AwayFromZero)}");
Console.WriteLine($"Math.Floor(-19.99) = {Math.Floor(-19.99)}, Math.Ceiling(19.01) = {Math.Ceiling(19.01)}");

long precise = 9_007_199_254_740_993;
double approx = precise;
Console.WriteLine($"long 9007199254740993 -> double -> long: {(long)approx}");

char letter = 'A';
int code = letter;
Console.WriteLine($"char -> int: {code}, int -> char: {(char)(code + 25)}");

decimal money = 10.75m;
double asDouble = (double)money;
Console.WriteLine($"decimal -> double: {asDouble}");

double tooBig = 1e20;
double notANumber = double.NaN;
Console.WriteLine($"(int)1e20 = {(int)tooBig}, (int)-1e20 = {(int)-tooBig}, (int)NaN = {(int)notANumber}");
