// Listing 9.14: recursion
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"5! = {Factorial(5)}, 20! = {Factorial(20)}");
Console.WriteLine($"Gcd(1071, 462) = {Gcd(1071, 462)}");

Countdown(3, 0);

int calls = 0;
Console.WriteLine($"Fib(25) = {Fib(25)} with {calls:N0} calls");
Console.WriteLine($"FibLoop(25) = {FibLoop(25)} with 24 loop steps");
Console.WriteLine($"FibLoop(90) = {FibLoop(90)}");

Console.WriteLine($"Depth(5000) = {Depth(5000)}");

static long Factorial(int n)
{
    if (n <= 1)
    {
        return 1;                       // base case: stops the recursion
    }
    return n * Factorial(n - 1);        // recursive case: a smaller problem
}

static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

static void Countdown(int n, int depth)
{
    string indent = new string(' ', depth * 2);
    Console.WriteLine($"{indent}enter Countdown({n})");
    if (n > 0)
    {
        Countdown(n - 1, depth + 1);
    }
    Console.WriteLine($"{indent}leave Countdown({n})");
}

long Fib(int n)
{
    calls++;
    return n < 2 ? n : Fib(n - 1) + Fib(n - 2);
}

static long FibLoop(int n)
{
    if (n < 2)
    {
        return n;
    }
    long previous = 0, current = 1;
    for (int i = 2; i <= n; i++)
    {
        long next = previous + current;
        previous = current;
        current = next;
    }
    return current;
}

static int Depth(int n) => n == 0 ? 0 : 1 + Depth(n - 1);
