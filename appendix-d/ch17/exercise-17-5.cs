// Exercise 17.5: Accounts whose withdrawals derived classes can replace
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Account[] accounts =
[
    new Account("RO01", 100m),
    new CheckingAccount("RO02", 100m, overdraftLimit: 200m),
    new SavingsAccount("RO03", 1000m),
    new FixedDepositAccount("RO04", 5000m, monthsToMaturity: 6),
];

foreach (Account account in accounts)
{
    Console.WriteLine($"{account.GetType().Name} {account.Number}, balance {account.Balance:F2}");
    decimal[] amounts = account is SavingsAccount ? [50m, 50m, 50m, 50m] : [150m, 150m];
    foreach (decimal amount in amounts)
    {
        if (TryWithdraw(account, amount))
        {
            Console.WriteLine($"  withdrew {amount:F2}, balance {account.Balance:F2}");
        }
    }
}

Console.WriteLine("Six months later:");
SavingsAccount savings = (SavingsAccount)accounts[2];
FixedDepositAccount deposit = (FixedDepositAccount)accounts[3];
savings.StartNewMonth();
for (int month = 0; month < 6; month++)
{
    deposit.PassMonth();
}
foreach (Account account in new Account[] { savings, deposit })
{
    if (TryWithdraw(account, 500m))
    {
        Console.WriteLine($"  {account.Number}: withdrew 500.00, balance {account.Balance:F2}");
    }
}

static bool TryWithdraw(Account account, decimal amount)
{
    try
    {
        account.Withdraw(amount);
        return true;
    }
    catch (BankException e)
    {
        Console.WriteLine($"  refused {amount:F2}: {e.Message}");
        return false;
    }
}

// The contract of Withdraw: the amount must be positive (ArgumentOutOfRangeException);
// the withdrawal either succeeds and lowers the balance by exactly the amount,
// or throws a BankException and changes nothing. Every override keeps this promise:
// each one changes only when a withdrawal is refused, always with a BankException,
// which code written for Account already expects to catch.
class Account
{
    public Account(string number, decimal balance)
    {
        Number = number;
        Balance = balance;
    }

    public string Number { get; }
    public decimal Balance { get; protected set; }

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Balance += amount;
    }

    public virtual void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > Balance)
        {
            throw new InsufficientFundsException(amount, Balance);
        }
        Balance -= amount;
    }
}

class CheckingAccount : Account
{
    public CheckingAccount(string number, decimal balance, decimal overdraftLimit)
        : base(number, balance) => OverdraftLimit = overdraftLimit;

    public decimal OverdraftLimit { get; }

    // The balance may go down to -OverdraftLimit
    public override void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > Balance + OverdraftLimit)
        {
            throw new InsufficientFundsException(amount, Balance + OverdraftLimit);
        }
        Balance -= amount;
    }
}

class SavingsAccount : Account
{
    private const int MaxWithdrawalsPerMonth = 3;
    private int withdrawalsThisMonth;

    public SavingsAccount(string number, decimal balance) : base(number, balance) { }

    public void StartNewMonth() => withdrawalsThisMonth = 0;

    public override void Withdraw(decimal amount)
    {
        if (withdrawalsThisMonth == MaxWithdrawalsPerMonth)
        {
            throw new WithdrawalLimitException(MaxWithdrawalsPerMonth);
        }
        base.Withdraw(amount);          // the balance check of Account
        withdrawalsThisMonth++;         // counted only if the withdrawal succeeded
    }
}

sealed class FixedDepositAccount : Account
{
    public FixedDepositAccount(string number, decimal balance, int monthsToMaturity)
        : base(number, balance) => MonthsToMaturity = monthsToMaturity;

    public int MonthsToMaturity { get; private set; }

    public void PassMonth() => MonthsToMaturity = Math.Max(0, MonthsToMaturity - 1);

    public sealed override void Withdraw(decimal amount)
    {
        if (MonthsToMaturity > 0)
        {
            throw new BankException($"The deposit matures in {MonthsToMaturity} month(s).");
        }
        base.Withdraw(amount);
    }
}

class BankException : Exception
{
    public BankException() { }
    public BankException(string message) : base(message) { }
    public BankException(string message, Exception innerException) : base(message, innerException) { }
}

class InsufficientFundsException(decimal requested, decimal available)
    : BankException($"Requested {requested:F2}, available {available:F2}.")
{
    public decimal Requested { get; } = requested;
    public decimal Available { get; } = available;
}

class WithdrawalLimitException(int limit) : BankException($"At most {limit} withdrawals per month.")
{
    public int Limit { get; } = limit;
}
