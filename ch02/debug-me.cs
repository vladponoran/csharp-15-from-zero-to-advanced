// Listing 2.6: a program with a bug to find with the debugger
int[] temperatures = [12, 15, 9, 18, 21];

int max = 0;
for (int i = 1; i < temperatures.Length; i++)
{
    if (temperatures[i] > max)
    {
        max = temperatures[i];
    }
}
Console.WriteLine($"Readings: {temperatures.Length}");
Console.WriteLine($"Highest:  {max}");

int min = 0;
for (int i = 1; i < temperatures.Length; i++)
{
    if (temperatures[i] < min)
    {
        min = temperatures[i];
    }
}
Console.WriteLine($"Lowest:   {min}");
