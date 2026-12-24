// Listing 3.2: the minimal toolkit, part 1: variables, decisions, loops and arrays
int[] temperatures = [12, 17, 23, 9, 31];     // an array of five int values
Console.WriteLine($"{temperatures.Length} readings, the first is {temperatures[0]}");

int sum = 0;
foreach (int t in temperatures)               // once for each element
{
    sum += t;
}
Console.WriteLine($"sum = {sum}");

for (int i = 0; i < temperatures.Length; i++) // i = 0, 1, 2, 3, 4
{
    if (temperatures[i] > 30)
    {
        Console.WriteLine($"reading {i}: {temperatures[i]} is hot");
    }
    else if (temperatures[i] < 10)
    {
        Console.WriteLine($"reading {i}: {temperatures[i]} is cold");
    }
}

int countdown = 3;
while (countdown > 0)
{
    Console.Write($"{countdown}... ");
    countdown--;
}
Console.WriteLine("go!");
