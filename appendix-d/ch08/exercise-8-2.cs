// Exercise 8.2 (solution): guessing a number by binary search
foreach (int secret in (int[])[1, 37, 64, 100])
{
    int low = 1, high = 100, guess, count = 0;
    Console.Write($"secret {secret,3}:");
    do
    {
        guess = (low + high) / 2;
        count++;
        Console.Write($" {guess}");
        if (guess < secret)
        {
            low = guess + 1;
        }
        else if (guess > secret)
        {
            high = guess - 1;
        }
    } while (guess != secret);
    Console.WriteLine($"  ({count} guesses)");
}
