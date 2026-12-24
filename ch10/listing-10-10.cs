// Listing 10.10: equality of arrays and the Array base type
int[][] first = [[1, 2], [3]];
int[][] second = [[1, 2], [3]];
Console.WriteLine($"first == second: {first == second}, first.Equals(second): {first.Equals(second)}");
Console.WriteLine($"first[0] == second[0]: {first[0] == second[0]}, JaggedEquals: {JaggedEquals(first, second)}");
second[1][0] = 4;
Console.WriteLine($"after second[1][0] = 4, JaggedEquals: {JaggedEquals(first, second)}");

Describe(new[] { 10, 20, 30 });
Describe(new string[2, 3]);
Describe(new double[2, 2, 2]);
Describe(first);

Array any = new int[3];                             // any array converts to Array
any.SetValue(7, 1);                                 // a value of the wrong type would throw
Console.WriteLine($"any.GetValue(1) = {any.GetValue(1)}, any is int[]: {any is int[]}");

static bool JaggedEquals(int[][] a, int[][] b)
{
    if (a.Length != b.Length)
    {
        return false;
    }
    for (int r = 0; r < a.Length; r++)
    {
        if (a[r].Length != b[r].Length)
        {
            return false;
        }
        for (int c = 0; c < a[r].Length; c++)
        {
            if (a[r][c] != b[r][c])
            {
                return false;
            }
        }
    }
    return true;
}

static void Describe(Array array)                   // accepts an array of any type and rank
{
    string sizes = "";
    for (int d = 0; d < array.Rank; d++)
    {
        sizes += (d > 0 ? " x " : "") + array.GetLength(d);
    }
    Console.WriteLine($"{array.GetType().Name,-11} rank {array.Rank}, {sizes}, {array.Length} element(s)");
}
