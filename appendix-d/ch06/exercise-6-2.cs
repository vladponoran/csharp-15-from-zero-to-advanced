// Exercise 6.2 (solution): a receipt with aligned columns
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string name1 = "Coffee", name2 = "Croissant", name3 = "Orange juice";
decimal price1 = 12.5m, price2 = 8.75m, price3 = 14m;
decimal total = price1 + price2 + price3;

Console.WriteLine($"{name1,-15}{price1,8:F2}");
Console.WriteLine($"{name2,-15}{price2,8:F2}");
Console.WriteLine($"{name3,-15}{price3,8:F2}");
Console.WriteLine(new string('-', 23));
Console.WriteLine($"{"Total",-15}{total,8:F2}");
