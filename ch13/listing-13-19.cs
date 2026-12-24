// Listing 13.19: encapsulation: private state, public operations, and an invariant
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

BankAccount account = new BankAccount("Ana", 100m);
account.Deposit(50m);
account.Withdraw(30m);
Try("withdraw 500", account, 500m);
Try("deposit -10", account, -10m);
Console.WriteLine($"balance: {account.GetBalance():F2}");
account.PrintHistory();

BankAccount other = new BankAccount("Bogdan", 0m);
account.TransferTo(other, 70m);
Console.WriteLine($"after transfer: Ana {account.GetBalance():F2}, Bogdan {other.GetBalance():F2}");

static void Try(string label, BankAccount account, decimal amount)
{
    try
    {
        if (label.StartsWith("withdraw"))
        {
            account.Withdraw(amount);
        }
        else
        {
            account.Deposit(amount);
        }
    }
    catch (Exception e) when (e is ArgumentOutOfRangeException or InvalidOperationException)
    {
        Console.WriteLine($"{label}: refused ({e.GetType().Name})");
    }
}

class BankAccount
{
    // Invariant: balance is never negative, and history lists every change in order.
    private readonly string owner;
    private decimal balance;
    private string[] history = new string[2];
    private int historyCount;

    public BankAccount(string owner, decimal initialBalance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initialBalance);
        this.owner = owner;
        balance = initialBalance;
        Record($"opened with {initialBalance:F2}");
        CheckInvariant();
    }

    public decimal GetBalance() => balance;

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        balance += amount;
        Record($"deposit {amount:F2}");
        CheckInvariant();
    }

    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > balance)
        {
            throw new InvalidOperationException($"Insufficient funds: {balance:F2} available.");
        }
        balance -= amount;
        Record($"withdrawal {amount:F2}");
        CheckInvariant();
    }

    public void TransferTo(BankAccount target, decimal amount)
    {
        Withdraw(amount);                           // validates and may throw before anything changes
        target.balance += amount;                   // private, but of the same class: allowed
        target.Record($"transfer {amount:F2} from {owner}");
        Record($"transfer {amount:F2} to {target.owner}");
        CheckInvariant();
        target.CheckInvariant();
    }

    public void PrintHistory()
    {
        Console.WriteLine($"history of {owner}:");
        for (int i = 0; i < historyCount; i++)
        {
            Console.WriteLine($"  {i + 1}. {history[i]}");
        }
    }

    private void CheckInvariant()                   // runs only in Debug builds
    {
        Debug.Assert(balance >= 0, $"negative balance for {owner}: {balance}");
        Debug.Assert(historyCount >= 1 && historyCount <= history.Length, "history count out of range");
    }

    private void Record(string entry)               // a private helper: not part of the public surface
    {
        if (historyCount == history.Length)
        {
            Array.Resize(ref history, history.Length * 2);
        }
        history[historyCount] = entry;
        historyCount++;
    }
}
