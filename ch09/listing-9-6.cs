// Listing 9.6: in and ref readonly parameters
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

decimal price = 199.99m;
decimal rate = 0.19m;

Console.WriteLine($"with in:          {WithTax(in price, in rate)}");
Console.WriteLine($"in can be omitted: {WithTax(price, rate)}");
Console.WriteLine($"a literal:         {WithTax(100m, 0.05m)}");   // the compiler passes a hidden copy

Console.WriteLine($"ref readonly:      {Discount(ref price, 10)}");
Console.WriteLine($"with in instead:   {Discount(in price, 10)}");

int counter = 0;
Alias(in counter, ref counter);          // both parameters refer to the same variable

static decimal WithTax(in decimal amount, in decimal taxRate)
{
    // amount = 0;   // error CS8331: Cannot assign to variable 'amount' or use it as the right hand side of a ref assignment because it is a readonly variable
    return Math.Round(amount * (1 + taxRate), 2);
}

static decimal Discount(ref readonly decimal amount, int percent)
{
    return amount - amount * percent / 100;
}

static void Alias(in int value, ref int source)
{
    Console.Write($"value = {value}");
    source = 99;                         // changes the caller's variable...
    Console.WriteLine($", after source = 99: value = {value}");   // ...which value also sees
}
