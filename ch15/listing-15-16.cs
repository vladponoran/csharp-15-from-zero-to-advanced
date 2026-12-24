// Listing 15.16: nested classes and static members, and a nested holder for lazy initialization
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"Account.BankName = {Account.BankName}");
Account.Statement statement = new Account.Statement();
statement.Print();
Console.WriteLine("asking for the rates");
Console.WriteLine($"rate for 12 months: {Account.GetRate(12)}%");
Console.WriteLine($"rate for 24 months: {Account.GetRate(24)}%");

class Account
{
    private static int opened = 2;                  // private to Account...

    public static string BankName => "Iasi Savings";

    public static int Opened => opened;

    private static int NextNumber() => opened + 1;

    public static decimal GetRate(int months) =>
        months >= 24 ? RateTable.Long : RateTable.Short;   // the first use of RateTable creates it

    public class Statement                          // a nested class
    {
        public void Print()
        {
            Console.WriteLine($"statement from {BankName}: {opened} accounts, " +   // private, but visible
                $"next number {NextNumber()}");                                     // to a nested class
        }
    }

    private static class RateTable                  // a holder: initialized only when first used
    {
        public static readonly decimal Short = Load("short", 2.5m);
        public static readonly decimal Long = Load("long", 3.75m);

        static RateTable() { }

        private static decimal Load(string name, decimal value)
        {
            Console.WriteLine($"  (loading the {name} rate)");
            return value;
        }
    }
}
