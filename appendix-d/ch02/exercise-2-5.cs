// Exercise 2.5 (solution): Listing 2.6 with both loops fixed
int[] temperatures = [12, 15, 9, 18, 21];

int max = temperatures[0];
for (int i = 1; i < temperatures.Length; i++)
{
    if (temperatures[i] > max)
    {
        max = temperatures[i];
    }
}
Console.WriteLine($"Readings: {temperatures.Length}");
Console.WriteLine($"Highest:  {max}");

int min = temperatures[0];
for (int i = 1; i < temperatures.Length; i++)
{
    if (temperatures[i] < min)
    {
        min = temperatures[i];
    }
}
Console.WriteLine($"Lowest:   {min}");
