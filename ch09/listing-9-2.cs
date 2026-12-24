// Listing 9.2: return: leaving a method early, even from inside loops
int[] numbers = [4, 8, 15, 16, 23, 42];
int[,] grid = { { 3, 5, 7 }, { 2, 9, 4 }, { 8, 1, 6 } };

Console.WriteLine($"IndexOf(15) = {IndexOf(numbers, 15)}, IndexOf(99) = {IndexOf(numbers, 99)}");
Console.WriteLine($"position of 9 in the grid: {FindInGrid(grid, 9)}");
Console.WriteLine($"position of 0 in the grid: {FindInGrid(grid, 0)}");
Report(-5);
Report(12);
Console.WriteLine(Classify(0));

static int IndexOf(int[] values, int wanted)
{
    for (int i = 0; i < values.Length; i++)
    {
        if (values[i] == wanted)
        {
            return i;            // leaves the loop and the method at once
        }
    }
    return -1;                   // reached only if the loop ended normally
}

static string FindInGrid(int[,] cells, int wanted)
{
    for (int r = 0; r < cells.GetLength(0); r++)
    {
        for (int c = 0; c < cells.GetLength(1); c++)
        {
            if (cells[r, c] == wanted)
            {
                return $"row {r}, column {c}";   // leaves both loops
            }
        }
    }
    return "not found";
}

static void Report(int value)
{
    if (value < 0)
    {
        Console.WriteLine($"{value}: negative values are ignored");
        return;                  // in a void method, return has no value
    }
    Console.WriteLine($"{value}: processed");
}

static string Classify(int n)
{
    if (n > 0)
    {
        return "positive";
    }
    else if (n < 0)
    {
        return "negative";
    }
    return "zero";               // without this line: error CS0161
}
