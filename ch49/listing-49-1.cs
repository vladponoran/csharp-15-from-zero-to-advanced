// Listing 49.1: tests without a framework
int failed = 0;
Check("a short book", 14, Rules.LoanDays(120));
Check("a long book", 21, Rules.LoanDays(412));
Check("exactly 300 pages", 21, Rules.LoanDays(300));
Console.WriteLine(failed == 0 ? "everything is fine" : $"{failed} check(s) failed");
return failed == 0 ? 0 : 1;

void Check(string name, int expected, int actual)
{
    if (expected == actual)
    {
        Console.WriteLine($"passed  {name}");
        return;
    }
    failed++;
    Console.WriteLine($"FAILED  {name}: expected {expected}, but it was {actual}");
}

static class Rules
{
    // A book with 300 pages or more may be kept for three weeks, a shorter one for two.
    public static int LoanDays(int pages) => pages > 300 ? 21 : 14;
}
