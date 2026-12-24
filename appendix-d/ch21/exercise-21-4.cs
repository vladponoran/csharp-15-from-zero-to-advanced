// Exercise 21.4: a Matrix class with a two-dimensional indexer and operators
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Matrix a = new Matrix(2, 3) { [0, 0] = 1, [0, 1] = 2, [0, 2] = 3, [1, 0] = 4, [1, 1] = 5, [1, 2] = 6 };
Matrix b = new Matrix(3, 2) { [0, 0] = 7, [0, 1] = 8, [1, 0] = 9, [1, 1] = 10, [2, 0] = 11, [2, 1] = 12 };
Console.WriteLine($"A =\n{a}");
Console.WriteLine($"A * B =\n{a * b}");
Console.WriteLine($"A + A =\n{a + a}");
Console.WriteLine($"2 * I =\n{2 * Matrix.Identity(2)}");

Matrix copy = new Matrix(2, 3);
for (int r = 0; r < 2; r++)
    for (int c = 0; c < 3; c++)
        copy[r, c] = a[r, c];
Console.WriteLine($"copy == A: {copy == a}, same hash: {copy.GetHashCode() == a.GetHashCode()}");
copy[1, 2] += 1;
Console.WriteLine($"after copy[1, 2] += 1: {copy == a}");
Console.WriteLine($"A * I == A: {a * Matrix.Identity(3) == a}");

try
{
    Matrix wrong = a + b;
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

sealed class Matrix : IEquatable<Matrix>
{
    private readonly double[,] cells;

    public Matrix(int rows, int columns)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        cells = new double[rows, columns];
    }

    public int Rows => cells.GetLength(0);
    public int Columns => cells.GetLength(1);

    public double this[int row, int column]
    {
        get => cells[row, column];
        set => cells[row, column] = value;
    }

    public static Matrix Identity(int size)
    {
        Matrix m = new Matrix(size, size);
        for (int i = 0; i < size; i++) m[i, i] = 1;
        return m;
    }

    public static Matrix operator +(Matrix x, Matrix y)
    {
        if (x.Rows != y.Rows || x.Columns != y.Columns)
            throw new ArgumentException($"Cannot add a {x.Rows}x{x.Columns} matrix and a {y.Rows}x{y.Columns} matrix.");
        Matrix result = new Matrix(x.Rows, x.Columns);
        for (int r = 0; r < x.Rows; r++)
            for (int c = 0; c < x.Columns; c++)
                result[r, c] = x[r, c] + y[r, c];
        return result;
    }

    public static Matrix operator *(Matrix x, Matrix y)
    {
        if (x.Columns != y.Rows)
            throw new ArgumentException($"Cannot multiply a {x.Rows}x{x.Columns} matrix by a {y.Rows}x{y.Columns} matrix.");
        Matrix result = new Matrix(x.Rows, y.Columns);
        for (int r = 0; r < x.Rows; r++)
            for (int c = 0; c < y.Columns; c++)
            {
                double sum = 0;
                for (int k = 0; k < x.Columns; k++) sum += x[r, k] * y[k, c];
                result[r, c] = sum;
            }
        return result;
    }

    public static Matrix operator *(double factor, Matrix m)
    {
        Matrix result = new Matrix(m.Rows, m.Columns);
        for (int r = 0; r < m.Rows; r++)
            for (int c = 0; c < m.Columns; c++)
                result[r, c] = factor * m[r, c];
        return result;
    }

    public bool Equals(Matrix? other)
    {
        if (other is null || other.Rows != Rows || other.Columns != Columns) return false;
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
                if (!this[r, c].Equals(other[r, c])) return false;
        return true;
    }

    public override bool Equals(object? obj) => Equals(obj as Matrix);

    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        hash.Add(Rows);
        hash.Add(Columns);
        foreach (double cell in cells) hash.Add(cell);
        return hash.ToHashCode();
    }

    public static bool operator ==(Matrix? x, Matrix? y) => x is null ? y is null : x.Equals(y);
    public static bool operator !=(Matrix? x, Matrix? y) => !(x == y);

    public override string ToString()
    {
        string text = "";
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++) text += $"{this[r, c],6}";
            if (r < Rows - 1) text += "\n";
        }
        return text;
    }
}
