// Listing 9.15: mutual recursion, memoization and a recursive local function
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"IsEven(10) = {IsEven(10)}, IsOdd(7) = {IsOdd(7)}, IsEven(7) = {IsEven(7)}");

long[] memo = new long[91];          // memo[n] holds F(n) once computed; 0 means "not yet"
int calls = 0;
Console.WriteLine($"FibMemo(25) = {FibMemo(25)} with {calls} calls");
calls = 0;
Console.WriteLine($"FibMemo(90) = {FibMemo(90)} with {calls} calls (25 values already known)");

Console.WriteLine($"SumOfDigits(9875) = {SumOfDigits(9875)}");

static bool IsEven(int n) => n == 0 || IsOdd(n - 1);
static bool IsOdd(int n) => n != 0 && IsEven(n - 1);

long FibMemo(int n)
{
    calls++;
    if (n < 2)
    {
        return n;
    }
    if (memo[n] == 0)
    {
        memo[n] = FibMemo(n - 1) + FibMemo(n - 2);
    }
    return memo[n];
}

static int SumOfDigits(int n)
{
    return Sum(n);

    static int Sum(int rest) => rest < 10 ? rest : rest % 10 + Sum(rest / 10);
}
