// Listing 14.5: a property is a pair of methods: ref arguments, stack traces and nameof
Account account = new Account();
account.Balance = 100;

int copy = account.Balance;                         // copy the value into a variable...
AddInterest(ref copy);                              // ...pass the variable by reference...
account.Balance = copy;                             // ...and store the result back
Console.WriteLine($"after interest: {account.Balance}");

account.Close();
try
{
    Console.WriteLine(account.Balance);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.Message}");
    Console.WriteLine(e.StackTrace!.Split('\n')[0].TrimEnd());
}
Console.WriteLine($"name of the property: {nameof(account.Balance)}");

static void AddInterest(ref int amount)
{
    amount += amount / 10;
}

class Account
{
    private int balance;
    private bool closed;

    public int Balance
    {
        get
        {
            if (closed)
            {
                throw new InvalidOperationException("The account is closed.");
            }
            return balance;
        }
        set => balance = value;
    }

    public void Close() => closed = true;
}
