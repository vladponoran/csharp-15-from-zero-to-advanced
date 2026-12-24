// Listing 13.8: a constructor that validates its arguments, and optional parameters
Account? account = null;
try
{
    account = new Account("Ana", -50);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name} for '{e.ParamName}': no object was created");
}
Console.WriteLine($"account is null: {account is null}");

Account first = new Account("Bogdan");              // the optional parameter takes its default
Account second = new Account("Carmen", 250);
Account third = new Account(owner: "Dan", balance: 75, currency: "EUR");
Console.WriteLine(first.Describe());
Console.WriteLine(second.Describe());
Console.WriteLine(third.Describe());

try
{
    new Account("   ");
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name} for '{e.ParamName}'");
}

class Account
{
    private readonly string owner;
    private readonly string currency;
    private decimal balance;

    public Account(string owner, decimal balance = 0, string currency = "RON")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        ArgumentOutOfRangeException.ThrowIfNegative(balance);
        this.owner = owner.Trim();
        this.balance = balance;
        this.currency = currency;
    }

    public string Describe() => $"{owner}: {balance} {currency}";
}
