// Listing 5.1: the arithmetic operators
int a = 17, b = 5;
Console.WriteLine($"a + b = {a + b}");
Console.WriteLine($"a - b = {a - b}");
Console.WriteLine($"a * b = {a * b}");
Console.WriteLine($"a / b = {a / b}");
Console.WriteLine($"a % b = {a % b}");
Console.WriteLine($"-a    = {-a}");

int price = 250;
int quantity = 3;
int discount = 50;
int total = price * quantity - discount;
Console.WriteLine($"total = {total}");

string first = "Ada", last = "Lovelace";
Console.WriteLine(first + " " + last);
Console.WriteLine("Total: " + total);
Console.WriteLine("1" + 2 + 3);
Console.WriteLine(1 + 2 + "3");

string? missing = null;
Console.WriteLine("[" + missing + "]");
Console.WriteLine("Grade: " + 'A');
Console.WriteLine('A' + 1);
