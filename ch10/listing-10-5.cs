// Listing 10.5: jagged arrays: arrays of arrays
int[][] triangle = new int[5][];                    // five rows, each still null
Console.WriteLine($"triangle[0] is null: {triangle[0] is null}");

for (int r = 0; r < triangle.Length; r++)
{
    triangle[r] = new int[r + 1];                   // row r has r + 1 elements
    triangle[r][0] = 1;
    triangle[r][r] = 1;
    for (int c = 1; c < r; c++)
    {
        triangle[r][c] = triangle[r - 1][c - 1] + triangle[r - 1][c];
    }
}

foreach (int[] row in triangle)
{
    Console.Write(new string(' ', (triangle.Length - row.Length) * 2));
    foreach (int value in row)
    {
        Console.Write($"{value,4}");
    }
    Console.WriteLine();
}

int[][] scores =
[
    [90, 85],
    [70],
    [100, 95, 80, 75],
];
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine($"student {i}: {scores[i].Length} grade(s), first {scores[i][0]}");
}

int[] shared = [1, 2, 3];
int[][] twoRows = [shared, shared];                // both rows are the same array
twoRows[0][0] = 50;
Console.WriteLine($"twoRows[1][0] = {twoRows[1][0]}");

try
{
    int[][] partial = new int[2][];
    Console.WriteLine(partial[1][0]);
}
catch (NullReferenceException)
{
    Console.WriteLine("partial[1][0]: NullReferenceException, the row was never created");
}
