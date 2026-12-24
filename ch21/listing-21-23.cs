// Listing 21.23: operators true, false, & and |, and how && and || use them
Check available = Check.Pass("on the shelf");
Check member = Check.Fail("membership expired");

Console.WriteLine($"available & member:  {available & member}");
Console.WriteLine($"available | member:  {available | member}");
Console.WriteLine($"!member:             {!member}");

Console.WriteLine("member && Lookup():");
Check both = member && Lookup("reservations");      // Lookup is not called
Console.WriteLine($"  result: {both}");
Console.WriteLine("available || Lookup():");
Check either = available || Lookup("reservations"); // Lookup is not called
Console.WriteLine($"  result: {either}");
Console.WriteLine("available && Lookup():");
Check needed = available && Lookup("reservations"); // Lookup is called
Console.WriteLine($"  result: {needed}");

if (available) Console.WriteLine("if uses operator true");

static Check Lookup(string what)
{
    Console.WriteLine($"  checking {what}...");
    return Check.Pass(what + " free");
}

readonly struct Check
{
    private Check(bool passed, string reason) { Passed = passed; Reason = reason; }

    public bool Passed { get; }
    public string Reason { get; }

    public static Check Pass(string reason) => new Check(true, reason);
    public static Check Fail(string reason) => new Check(false, reason);

    public static bool operator true(Check c) => c.Passed;
    public static bool operator false(Check c) => !c.Passed;

    public static Check operator &(Check a, Check b) =>
        !a.Passed ? a : !b.Passed ? b : Pass($"{a.Reason}, {b.Reason}");
    public static Check operator |(Check a, Check b) =>
        a.Passed ? a : b.Passed ? b : Fail($"{a.Reason}, {b.Reason}");
    public static Check operator !(Check c) => new Check(!c.Passed, "not " + c.Reason);

    public override string ToString() => $"{(Passed ? "pass" : "fail")} ({Reason})";
}
