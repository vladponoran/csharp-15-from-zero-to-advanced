// Exercise 8.4 (solution): running totals with continue and break
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

decimal[] expenses = [45.5m, 12m, -3m, 80.25m, 0m, 99m, 7m];
decimal total = 0, largest = 0;
int validDays = 0;

foreach (decimal e in expenses)
{
    if (e == 0)
    {
        break;
    }
    if (e < 0)
    {
        Console.WriteLine($"ignoring invalid value {e}");
        continue;
    }
    total += e;
    validDays++;
    if (e > largest)
    {
        largest = e;
    }
}
Console.WriteLine($"total {total}, valid days {validDays}, largest {largest}");
