// Listing 29.5: multicast delegates: combining, calling, removing
using System.Globalization;
using static Handlers;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Notify? all = ToScreen;
all += ToLog;                                  // all now holds two methods
all += ToScreen;                               // the same method may appear twice
Console.WriteLine($"methods in the list: {all.GetInvocationList().Length}");
all("book returned");                          // calls them in the order they were added

Notify before = all;                           // a delegate is immutable: += builds a new one
all -= ToScreen;                               // removes the LAST occurrence
Console.WriteLine($"after -=: {Names(all)}; the copy still has: {Names(before)}");
all -= Ignored;                                // removing a method that is not there: no change
all -= ToLog;
all -= ToScreen;
Console.WriteLine($"after removing everything: {Names(all)}, null: {all is null}");

Rate rates = OnePercent;
rates += TenPercent;
Console.WriteLine($"a multicast delegate returns the last result: {rates(200m)}");
foreach (Rate rate in rates.GetInvocationList())   // to see every result, call them one by one
{
    Console.WriteLine($"  {rate.Method.Name}: {rate(200m)}");
}

Notify risky = ToScreen;
risky += Fail;
risky += ToLog;
try
{
    risky("overdue");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"stopped at the second method: {e.Message}; ToLog never ran");
}

static string Names(Notify? notify)
{
    if (notify is null)
    {
        return "(none)";
    }
    Delegate[] list = notify.GetInvocationList();
    string[] names = new string[list.Length];
    for (int i = 0; i < list.Length; i++)
    {
        names[i] = list[i].Method.Name;
    }
    return string.Join(" + ", names);
}

delegate void Notify(string message);
delegate decimal Rate(decimal amount);

static class Handlers
{
    public static void ToScreen(string message) => Console.WriteLine($"  screen: {message}");
    public static void ToLog(string message) => Console.WriteLine($"  log:    {message}");
    public static void Ignored(string message) { }
    public static void Fail(string message) => throw new InvalidOperationException("the printer is off");
    public static decimal OnePercent(decimal amount) => amount * 0.01m;
    public static decimal TenPercent(decimal amount) => amount * 0.10m;
}
