// Exercise 9.1 (solution): digit sum and digital root
foreach (int n in (int[])[0, 7, 38, 9875, 123456789])
{
    Console.WriteLine($"{n,10}: DigitSum = {DigitSum(n),2}, DigitalRoot = {DigitalRoot(n)}, recursive = {DigitalRootRecursive(n)}");
}

static int DigitSum(int n)
{
    int sum = 0;
    while (n > 0)
    {
        sum += n % 10;
        n /= 10;
    }
    return sum;
}

static int DigitalRoot(int n)
{
    while (n >= 10)
    {
        n = DigitSum(n);
    }
    return n;
}

static int DigitalRootRecursive(int n) => n < 10 ? n : DigitalRootRecursive(DigitSum(n));
