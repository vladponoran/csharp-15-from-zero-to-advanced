// Exercise 8.3 (solution): prime numbers below 60
int fastSteps = 0, slowSteps = 0;
for (int candidate = 2; candidate < 60; candidate++)
{
    bool isPrime = true;
    for (int d = 2; d * d <= candidate; d++)
    {
        fastSteps++;
        if (candidate % d == 0)
        {
            isPrime = false;
            break;
        }
    }
    if (isPrime)
    {
        Console.Write($"{candidate} ");
    }

    for (int d = 2; d < candidate; d++)
    {
        slowSteps++;
        if (candidate % d == 0)
        {
            break;
        }
    }
}
Console.WriteLine();
Console.WriteLine($"inner steps up to the square root: {fastSteps}, up to candidate - 1: {slowSteps}");
