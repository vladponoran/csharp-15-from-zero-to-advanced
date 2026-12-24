// Exercise 8.1 (solution): reversing a number
foreach (int n in (int[])[12321, 1230, 7, 0])
{
    Console.WriteLine($"{n}: reversed {Reverse(n)}, palindrome: {IsPalindrome(n)}");
}

static int Reverse(int n)
{
    int result = 0;
    while (n > 0)
    {
        result = result * 10 + n % 10;
        n /= 10;
    }
    return result;
}

static bool IsPalindrome(int n) => n == Reverse(n);
