// Challenge 16: a small banking hierarchy
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

CheckingAccount checking = new CheckingAccount("RO01-CHK", "Ana");
SavingsAccount savings = new SavingsAccount("RO02-SAV", "Ana");
checking.Deposit(100m);
savings.Deposit(1000m);
Console.WriteLine(checking);
Console.WriteLine(savings);

checking.Withdraw(250m);                            // uses the overdraft
Console.WriteLine($"after withdrawing 250: {checking}");

TryWithdraw(checking, 100m);
for (int i = 1; i <= 4; i++)
{
    TryWithdraw(savings, 10m);
}
savings.StartNewMonth();
TryWithdraw(savings, 10m);
Console.WriteLine(savings);

TryTransfer(savings, checking, 500m);
TryTransfer(checking, savings, 1000m);
TryTransfer(savings, checking, 5000m);
Console.WriteLine(checking);
Console.WriteLine(savings);

Account sameNumber = new CheckingAccount("RO01-CHK", "someone else");
Account otherClass = new SavingsAccount("RO01-CHK", "Ana");
Console.WriteLine($"equal to same number and class: {checking.Equals(sameNumber)}, to another class: {checking.Equals(otherClass)}");

static void TryWithdraw(Account account, decimal amount)
{
    try
    {
        account.Withdraw(amount);
        Console.WriteLine($"  withdrew {amount:F2} from {account.Number}");
    }
    catch (BankException e)
    {
        Console.WriteLine($"  {e.GetType().Name}: {e.Message}");
    }
}

static void TryTransfer(Account from, Account to, decimal amount)
{
    try
    {
        Account.Transfer(from, to, amount);
        Console.WriteLine($"  transferred {amount:F2} from {from.Number} to {to.Number}");
    }
    catch (TransferFailedException e)
    {
        Console.WriteLine($"  {e.Message}");
        Console.WriteLine($"    inner {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
    }
}

class BankException : Exception
{
    public BankException() { }
    public BankException(string? message) : base(message) { }
    public BankException(string? message, Exception? innerException) : base(message, innerException) { }
}

class InsufficientFundsException : BankException
{
    public InsufficientFundsException(decimal requested, decimal available)
        : base($"Requested {requested:F2}, but only {available:F2} is available.")
    {
        Requested = requested;
        Available = available;
    }

    public decimal Requested { get; }
    public decimal Available { get; }
}

class WithdrawalLimitException : BankException
{
    public WithdrawalLimitException(int limit)
        : base($"The limit of {limit} withdrawals per month has been reached.") => Limit = limit;

    public int Limit { get; }
}

class TransferFailedException : BankException
{
    public TransferFailedException(string from, string to, Exception innerException)
        : base($"The transfer from {from} to {to} failed.", innerException)
    {
        From = from;
        To = to;
    }

    public string From { get; }
    public string To { get; }
}

class Account
{
    private decimal balance;
    private int withdrawalsThisMonth;

    protected Account(string number, string owner)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        Number = number;
        Owner = owner;
    }

    public string Number { get; }
    public string Owner { get; }
    public decimal Balance => balance;

    protected decimal OverdraftLimit { get; init; }
    protected int MaxWithdrawalsPerMonth { get; init; }

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (MaxWithdrawalsPerMonth > 0 && withdrawalsThisMonth >= MaxWithdrawalsPerMonth)
        {
            throw new WithdrawalLimitException(MaxWithdrawalsPerMonth);
        }
        decimal available = balance + OverdraftLimit;
        if (amount > available)
        {
            throw new InsufficientFundsException(amount, available);
        }
        balance -= amount;
        withdrawalsThisMonth++;
    }

    public void StartNewMonth() => withdrawalsThisMonth = 0;

    public static void Transfer(Account from, Account to, decimal amount)
    {
        try
        {
            from.Withdraw(amount);
        }
        catch (BankException e)
        {
            throw new TransferFailedException(from.Number, to.Number, e);
        }
        to.Deposit(amount);
    }

    public override bool Equals(object? obj) =>
        obj is not null && obj.GetType() == GetType() && Number == ((Account)obj).Number;

    public override int GetHashCode() => Number.GetHashCode();

    public override string ToString() => $"{GetType().Name} {Number} ({Owner}): {Balance:F2}";
}

class CheckingAccount : Account
{
    public CheckingAccount(string number, string owner) : base(number, owner) => OverdraftLimit = 200m;
}

class SavingsAccount : Account
{
    public SavingsAccount(string number, string owner) : base(number, owner) => MaxWithdrawalsPerMonth = 3;
}
