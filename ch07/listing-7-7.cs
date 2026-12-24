// Listing 7.7: patterns and when clauses in a switch statement
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

foreach (double t in (double[])[-12.5, 0, 7, 18.5, 24, 41, double.NaN])
{
    switch (t)
    {
        case double.NaN:
            Console.WriteLine($"{t,6}: no reading");
            break;
        case < 0:
            Console.WriteLine($"{t,6}: freezing");
            break;
        case 0:
            Console.WriteLine($"{t,6}: exactly zero");
            break;
        case >= 18 and <= 25:
            Console.WriteLine($"{t,6}: comfortable");
            break;
        case > 35:
            Console.WriteLine($"{t,6}: heat warning");
            break;
        default:
            Console.WriteLine($"{t,6}: ordinary");
            break;
    }
}

foreach (int n in (int[])[4, 7, 10, 15])
{
    switch (n)
    {
        case var even when even % 2 == 0 && even > 5:
            Console.WriteLine($"{n}: even and greater than 5");
            break;
        case var even when even % 2 == 0:
            Console.WriteLine($"{n}: even");
            break;
        case int odd when odd % 5 == 0:
            Console.WriteLine($"{n}: odd multiple of 5");
            break;
        default:
            Console.WriteLine($"{n}: other");
            break;
    }
}
