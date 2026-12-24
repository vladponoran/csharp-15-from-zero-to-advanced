// Listing 8.1: the while loop
int n = 90_715;
int sum = 0, digits = 0;
while (n > 0)
{
    sum += n % 10;
    n /= 10;
    digits++;
}
Console.WriteLine($"digits: {digits}, sum of digits: {sum}");

int zero = 0;
int iterations = 0;
while (zero > 0)
{
    iterations++;
}
Console.WriteLine($"condition false at the start: {iterations} iterations");

int value = 27, steps = 0;
while (value != 1)
{
    value = value % 2 == 0 ? value / 2 : 3 * value + 1;
    steps++;
}
Console.WriteLine($"Collatz sequence from 27 reaches 1 after {steps} steps");

int attempts = 0;
while (true)
{
    attempts++;
    if (attempts * attempts > 50)
    {
        break;
    }
}
Console.WriteLine($"while (true) left with break after {attempts} attempts");
