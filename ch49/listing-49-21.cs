// Listing 49.21: events
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.ComponentModel;
using Xunit;

public class AccountTests
{
    private readonly Account account = new();

    [Fact]
    public void A_payment_is_announced()
    {
        account.Charge(5m);
        var raised = Assert.Raises<decimal>(
            handler => account.Paid += handler,
            handler => account.Paid -= handler,
            () => account.Pay(2m));

        Assert.Same(account, raised.Sender);
        Assert.Equal(2m, raised.Arguments);
    }

    [Fact]
    public void Nothing_is_announced_if_nothing_is_owed()
    {
        var payments = new List<decimal>();
        account.Paid += (_, amount) => payments.Add(amount);
        account.Pay(2m);
        Assert.Empty(payments);
    }

    [Fact]
    public void The_window_learns_of_the_new_balance() =>
        Assert.PropertyChanged(account, nameof(Account.Balance), () => account.Charge(5m));

    [Fact]
    public void The_window_learns_of_a_payment()                   // fails: Pay has forgotten something
    {
        account.Charge(5m);
        Assert.PropertyChanged(account, nameof(Account.Balance), () => account.Pay(2m));
    }
}

public class Account : INotifyPropertyChanged
{
    private decimal balance;

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler<decimal>? Paid;

    public decimal Balance => balance;

    public void Charge(decimal amount)
    {
        balance += amount;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Balance)));
    }

    public void Pay(decimal amount)
    {
        if (balance == 0)
        {
            return;
        }
        balance -= amount;
        Paid?.Invoke(this, amount);
    }
}
