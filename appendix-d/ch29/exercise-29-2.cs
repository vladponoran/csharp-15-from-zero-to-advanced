// Exercise 29.2: a retry helper that takes the work and the reaction to failures as delegates
int attemptsMade = 0;
string flaky = Retry.Run(() =>
{
    attemptsMade++;                                    // captured: the lambda changes the outer variable
    if (attemptsMade < 3)
    {
        throw new IOException($"the server is busy (attempt {attemptsMade})");
    }
    return "catalog downloaded";
}, attempts: 5, onError: (attempt, e) => Console.WriteLine($"  attempt {attempt} failed: {e.Message}"));
Console.WriteLine($"{flaky} after {attemptsMade} attempts");

try
{
    Retry.Run<int>(() => throw new IOException("the disk is gone"), attempts: 2);
}
catch (IOException e)
{
    Console.WriteLine($"gave up: {e.Message}");
}

try
{
    Retry.Run(() => 1, attempts: 0);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"rejected: {e.ParamName}");
}

static class Retry
{
    public static T Run<T>(Func<T> work, int attempts, Action<int, Exception>? onError = null)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(attempts);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return work();
            }
            catch (Exception e) when (attempt < attempts)
            {
                onError?.Invoke(attempt, e);               // the last failure is not caught: it propagates
            }
        }
    }
}
