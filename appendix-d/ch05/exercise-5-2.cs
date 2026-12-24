// Exercise 5.2 (solution): change with / and %
int paid = 5000;      // 50.00, in cents
int price = 1365;     // 13.65, in cents
int change = paid - price;
Console.WriteLine($"Change: {change / 100}.{change % 100:D2}");

int[] units = [2000, 1000, 500, 100, 50, 10, 5, 1];
int rest = change;
foreach (int unit in units)
{
    int pieces = rest / unit;
    rest %= unit;
    Console.WriteLine($"{unit / 100}.{unit % 100:D2} x {pieces}");
}
