// Exercise 28.2: a matrix that can be walked in several orders
using System.Collections;

var m = new Matrix<int>(2, 3);
int next = 1;
for (int r = 0; r < m.Rows; r++)
{
    for (int c = 0; c < m.Columns; c++)
    {
        m[r, c] = next++;
    }
}
Console.WriteLine($"foreach (rows):   {string.Join(" ", m)}");
Console.WriteLine($"by columns:       {string.Join(" ", m.ByColumns())}");
Console.WriteLine($"row 1:            {string.Join(" ", m.Row(1))}");
Console.WriteLine($"column 2:         {string.Join(" ", m.Column(2))}");
Console.WriteLine($"diagonal:         {string.Join(" ", m.Diagonal())}");
try
{
    IEnumerable<int> wrong = m.Row(5);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Row(5): rejected, {e.ParamName}");
}

sealed class Matrix<T>(int rows, int columns) : IEnumerable<T>
{
    private readonly T[,] cells = new T[rows, columns];

    public int Rows => rows;
    public int Columns => columns;

    public T this[int row, int column]
    {
        get => cells[row, column];
        set => cells[row, column] = value;
    }

    public IEnumerator<T> GetEnumerator()                  // row after row
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                yield return cells[r, c];
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<T> ByColumns()
    {
        for (int c = 0; c < columns; c++)
        {
            for (int r = 0; r < rows; r++)
            {
                yield return cells[r, c];
            }
        }
    }

    public IEnumerable<T> Row(int row)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, rows);
        return Walk(cells, row, columns);

        static IEnumerable<T> Walk(T[,] cells, int row, int columns)
        {
            for (int c = 0; c < columns; c++) yield return cells[row, c];
        }
    }

    public IEnumerable<T> Column(int column)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(column);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, columns);
        return Walk(cells, column, rows);

        static IEnumerable<T> Walk(T[,] cells, int column, int rows)
        {
            for (int r = 0; r < rows; r++) yield return cells[r, column];
        }
    }

    public IEnumerable<T> Diagonal()
    {
        for (int i = 0; i < Math.Min(rows, columns); i++)
        {
            yield return cells[i, i];
        }
    }
}
