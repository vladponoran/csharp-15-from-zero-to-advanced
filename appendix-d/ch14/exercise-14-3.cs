// Exercise 14.3: an account with a primary constructor
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

BankAccount ana = new BankAccount("  Ana Pop ", 100m);
BankAccount bogdan = new BankAccount("Bogdan");
ana.Deposit(50m);
ana.Withdraw(30m);
bogdan.Deposit(20m);
Console.WriteLine(ana.Describe());
Console.WriteLine(bogdan.Describe());

try
{
    bogdan.Withdraw(25m);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"refused: {e.Message}");
}

try
{
    BankAccount nobody = new BankAccount("", 10m);
}
catch (ArgumentException e)
{
    Console.WriteLine($"refused: {e.Message}");
}

class BankAccount(string owner, decimal openingBalance)
{
    public string Owner { get; } = string.IsNullOrWhiteSpace(owner)
        ? throw new ArgumentException("An account needs an owner.", nameof(owner))
        : owner.Trim();

    public decimal Balance { get; private set; } = openingBalance >= 0
        ? openingBalance
        : throw new ArgumentOutOfRangeException(nameof(openingBalance));

    public int Operations { get; private set; }

    public BankAccount(string owner) : this(owner, 0m)
    {
    }

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Balance += amount;
        Operations++;
    }

    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > Balance)
        {
            throw new InvalidOperationException($"{Owner} has only {Balance:F2}.");
        }
        Balance -= amount;
        Operations++;
    }

    public string Describe() => $"{Owner}: {Balance:F2} after {Operations} operation(s)";
}
