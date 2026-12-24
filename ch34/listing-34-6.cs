// Listing 34.6: relational and logical patterns that the compiler refuses or questions (build only)
string author = "Austen";
bool available = true;
double price = 12.5;
decimal fine = 3m;
int pages = 400;
object item = pages;

// Relational patterns need a type with an order, and a constant that is a number
Console.WriteLine(author is < "M");
Console.WriteLine(available is > false);
Console.WriteLine(price is < double.NaN);
Console.WriteLine(fine is > 2.5);

// Patterns that can never match, and parts that add nothing
Console.WriteLine(pages is < 100 and > 500);
Console.WriteLine(pages is not 100 or 200);

// Variables cannot be declared under or: neither variable would be certain to have a value
Console.WriteLine(item is int count or long total);
