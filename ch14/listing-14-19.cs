// Listing 14.19: captured parameters: hidden state, mutable, and sometimes stored twice
Logger log = new Logger("app");
log.Write("started");
log.Rename("app-v2");                               // assigns the captured parameter
log.Write("renamed");

Account account = new Account("Ana", 100);
account.Deposit(50);                                // changes the captured parameter balance
Console.WriteLine($"Balance property: {account.Balance}, Report(): {account.Report()}");

class Logger(string prefix)
{
    public void Write(string message) => Console.WriteLine($"[{prefix}] {message}");

    public void Rename(string newPrefix) => prefix = newPrefix;   // parameters are mutable
}

class Account(string owner, int balance)
{
    public int Balance { get; } = balance;           // a copy, taken once, at construction

    public void Deposit(int amount) => balance += amount;    // uses the captured parameter

    public string Report() => $"{owner}: {balance}";
}
