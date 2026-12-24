// Listing 29.17: the names that the compiler gives to lambdas, as a stack trace shows them
int[] copies = [2, 1, 0];
Func<int, int> perCopy = n => 12 / n;                    // fails for 0
Action report = () =>
{
    foreach (int n in copies)
    {
        Console.WriteLine($"12 / {n} = {perCopy(n)}");
    }
};

Console.WriteLine($"perCopy.Method: {perCopy.Method.Name}");
Console.WriteLine($"report.Method:  {report.Method.Name}");
Console.WriteLine($"declared in:    {perCopy.Method.DeclaringType}");
try
{
    Library.Run(report);
}
catch (DivideByZeroException e)
{
    Console.WriteLine(e.StackTrace);
}

static class Library
{
    public static void Run(Action action) => action();
}
