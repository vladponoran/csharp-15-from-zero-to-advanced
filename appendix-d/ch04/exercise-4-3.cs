// Exercise 4.3 (solution): money with double and decimal
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double unitPriceD = 0.10;
double totalD = unitPriceD * 3;
Console.WriteLine($"double:  {totalD}, equals 0.30: {totalD == 0.30}");

decimal unitPriceM = 0.10m;
decimal totalM = unitPriceM * 3;
Console.WriteLine($"decimal: {totalM}, equals 0.30: {totalM == 0.30m}");
