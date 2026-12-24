// Exercise 12.2 (solution): retrying an operation that sometimes fails
int calls = 0;
Console.WriteLine($"result: {Retry(1, 4)}");
try
{
    Retry(2, 3);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"gave up: {e.Message}");
}

string Retry(int operation, int maxAttempts)
{
    for (int attempt = 1; ; attempt++)
    {
        try
        {
            return Operation(operation);
        }
        catch (InvalidOperationException e) when (attempt < maxAttempts)
        {
            Console.WriteLine($"  attempt {attempt} failed ({e.Message}), retrying");
        }
        finally
        {
            Console.WriteLine($"  attempt {attempt} finished");
        }
    }
}

string Operation(int kind)
{
    calls++;
    if (kind == 1 && calls < 3)
    {
        throw new InvalidOperationException($"temporary failure on call {calls}");
    }
    if (kind == 2)
    {
        throw new InvalidOperationException($"permanent failure on call {calls}");
    }
    return $"success on call {calls}";
}
