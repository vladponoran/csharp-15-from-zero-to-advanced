// Listing 8.9: labeled break and continue (new in C# 15)
int[][] matrix = [[4, 7, 1], [9, -2, 6], [3, 8, 5]];

// 1. Leave both loops as soon as a negative number is found.
int foundRow = -1, foundCol = -1;
search:
for (int r = 0; r < matrix.Length; r++)
{
    for (int c = 0; c < matrix[r].Length; c++)
    {
        if (matrix[r][c] < 0)
        {
            foundRow = r;
            foundCol = c;
            break search;
        }
    }
}
Console.WriteLine($"first negative at row {foundRow}, column {foundCol}");

// 2. Skip the rest of a row as soon as it contains a value above 8.
rows:
foreach (int[] row in matrix)
{
    int sum = 0;
    foreach (int value in row)
    {
        if (value > 8)
        {
            Console.WriteLine($"row starting with {row[0]}: contains {value}, skipped");
            continue rows;
        }
        sum += value;
    }
    Console.WriteLine($"row starting with {row[0]}: sum {sum}");
}

// 3. A labeled break from inside a switch leaves the loop, not only the switch.
string[] commands = ["add", "add", "quit", "add"];
int added = 0;
reading:
foreach (string command in commands)
{
    switch (command)
    {
        case "add":
            added++;
            break;
        case "quit":
            break reading;
    }
}
Console.WriteLine($"added {added} items before quit");

// 4. The same search without labels: a flag and two breaks.
bool stop = false;
int steps = 0;
for (int r = 0; r < matrix.Length && !stop; r++)
{
    for (int c = 0; c < matrix[r].Length; c++)
    {
        steps++;
        if (matrix[r][c] < 0)
        {
            stop = true;
            break;
        }
    }
}
Console.WriteLine($"with a flag: stopped after {steps} steps");
