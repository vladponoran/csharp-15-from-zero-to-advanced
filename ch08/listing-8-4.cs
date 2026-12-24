// Listing 8.4: the for loop and its variations
for (int i = 0; i < 5; i++)
{
    Console.Write($"{i} ");
}
Console.WriteLine("<- 0 to 4");

for (int i = 10; i > 0; i -= 3)
{
    Console.Write($"{i} ");
}
Console.WriteLine("<- counting down by 3");

for (int lo = 0, hi = 9; lo < hi; lo++, hi--)
{
    Console.Write($"({lo},{hi}) ");
}
Console.WriteLine("<- two variables");

int[] data = [3, 8, 1, 9, 4];
int max = data[0];
for (int i = 1; i < data.Length; i++)
{
    if (data[i] > max)
    {
        max = data[i];
    }
}
Console.WriteLine($"maximum: {max}");

int power = 1;
for (; power < 1000; power *= 2)
{
}
Console.WriteLine($"first power of 2 >= 1000: {power}");

int k = 0;
for (;;)
{
    if (++k == 4)
    {
        break;
    }
}
Console.WriteLine($"for (;;) ended with k = {k}");

for (int row = 1; row <= 3; row++)
{
    for (int col = 1; col <= 4; col++)
    {
        Console.Write($"{row * col,4}");
    }
    Console.WriteLine();
}
