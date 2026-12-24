// Listing 52.17: two old ways out of two loops
string[] rows = ["XX.X", "X..X", "XXXX", "...X"];           // X: taken

for (int row = 0; row < rows.Length; row++)
{
    bool hasFreeSeat = false;
    foreach (char seat in rows[row])
    {
        if (seat == '.')
        {
            hasFreeSeat = true;
            break;
        }
    }
    if (hasFreeSeat)
    {
        continue;
    }
    Console.WriteLine($"row {row} is full");
}

string pair = "no two seats together";
for (int row = 0; row < rows.Length; row++)
{
    for (int seat = 1; seat < rows[row].Length; seat++)
    {
        if (rows[row][seat - 1] == '.' && rows[row][seat] == '.')
        {
            pair = $"two seats together: row {row}, from seat {seat - 1}";
            goto found;
        }
    }
}
found:
Console.WriteLine(pair);
