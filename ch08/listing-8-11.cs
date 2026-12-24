// Listing 8.11: goto
int attempt = 0;
retry:
attempt++;
Console.WriteLine($"attempt {attempt}");
if (attempt < 3)
{
    goto retry;
}
Console.WriteLine("succeeded");

int n = 7;
if (n % 2 == 1)
{
    goto odd;
}
Console.WriteLine("even");
goto done;
odd:
Console.WriteLine("odd");
done:
Console.WriteLine("done");

// The same retry loop, written without goto:
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"loop attempt {i}");
}
