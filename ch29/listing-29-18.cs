// Listing 29.18: a lambda captures variables, not values
int limit = 1900;
Func<int, bool> isModern = year => year > limit;        // uses the variable limit
Console.WriteLine($"1965 modern with limit {limit}: {isModern(1965)}");
limit = 1970;                                           // change the variable after the lambda exists
Console.WriteLine($"1965 modern with limit {limit}: {isModern(1965)}");

int calls = 0;
Action count = () => calls++;                           // a lambda can also change it
count();
count();
Console.WriteLine($"calls after two calls: {calls}");

// A captured local outlives the method that declared it.
Func<int> nextTicket = MakeCounter(100);
Func<int> otherDesk = MakeCounter(500);
Console.WriteLine($"tickets: {nextTicket()}, {nextTicket()}, {nextTicket()}; other desk: {otherDesk()}");

// Two lambdas created in the same call share the same variable.
var (add, read) = MakeAccount();
add(30);
add(12);
Console.WriteLine($"balance read by the second lambda: {read()}");

static Func<int> MakeCounter(int start)
{
    int next = start;                                   // a local of MakeCounter...
    return () => next++;                                // ...still alive after MakeCounter returns
}

static (Action<int> Add, Func<int> Read) MakeAccount()
{
    int balance = 0;
    return (amount => balance += amount, () => balance);
}
