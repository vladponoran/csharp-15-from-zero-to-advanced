// Listing 21.30: an indexer with two parameters, and index initializers
SeatMap room = new SeatMap(3, 4)
{
    [0, 'A'] = "Ana",                  // index initializers: the set accessor, after the constructor
    [1, 'C'] = "Ion",
    [2, 'D'] = "Mara",
};
room[1, 'C'] = null;                   // free a seat
room[0, 'B'] ??= "Dan";
room.Print();
Console.WriteLine($"room[2, 'D'] = {room[2, 'D']}, free seats: {room.Free}");

try
{
    Console.WriteLine(room[0, 'E']);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.ParamName}: {e.ActualValue}");
}

class SeatMap(int rows, int seatsPerRow)
{
    private readonly string?[,] seats = new string?[rows, seatsPerRow];

    public string? this[int row, char seat]
    {
        get => seats[row, Column(seat)];
        set => seats[row, Column(seat)] = value;
    }

    public int Free
    {
        get
        {
            int free = 0;
            foreach (string? reader in seats)
                if (reader is null) free++;
            return free;
        }
    }

    private int Column(char seat)
    {
        int column = seat - 'A';
        if (column < 0 || column >= seats.GetLength(1))
            throw new ArgumentOutOfRangeException(nameof(seat), seat, "No such seat.");
        return column;
    }

    public void Print()
    {
        for (int r = 0; r < seats.GetLength(0); r++)
        {
            Console.Write($"row {r}: ");
            for (int c = 0; c < seats.GetLength(1); c++)
                Console.Write($"{(char)('A' + c)}={seats[r, c] ?? "-",-5}");
            Console.WriteLine();
        }
    }
}
