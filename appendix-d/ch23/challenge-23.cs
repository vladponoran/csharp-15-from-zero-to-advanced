// Challenge 23: a text table with extension members
string csv = """
    Title,Author,Year
    Dune,Frank Herbert,1965
    Emma,Jane Austen,1815
    Walden,Henry David Thoreau,1854
    """;

Table books = Table.Parse(csv);                  // a static extension method
Console.WriteLine(books.Render());

Console.WriteLine($"\nbooks[1, \"Author\"]: {books[1, "Author"]}");   // an indexer by column name
books[2, "Year"] = "1854 (first edition)";      // its set accessor
Console.WriteLine($"last row: {string.Join(" | ", books[^1])}");     // Count and this[int]

books += ["Beloved", "Toni Morrison", "1987"];  // an extension compound assignment operator
Table middle = books[1..3];                      // Count and Slice
Console.WriteLine($"\nrows 1..3:\n{middle.Render()}");

Table more = Table.Parse("""
    Title,Author,Year
    Ulysses,James Joyce,1922
    """);
Table all = books + more;                        // an extension binary operator
Console.WriteLine($"\nall {all.Count} rows, widest column: {all.Widths.Largest()}");
Console.WriteLine(all.Render());

try
{
    Console.WriteLine(books[0, "Publisher"]);
}
catch (ArgumentException e)
{
    Console.WriteLine($"\n{e.GetType().Name}: {e.Message}");
}

// The vendor's class: rows of cells and a header, nothing more
sealed class Table
{
    private string[][] rows = [];

    public Table(string[] columns) => Columns = columns;

    public string[] Columns { get; }
    public int RowCount => rows.Length;
    public string GetCell(int row, int column) => rows[row][column];
    public void SetCell(int row, int column, string text) => rows[row][column] = text;
    public string[] GetRow(int row) => rows[row];

    public void AddRow(string[] cells)
    {
        if (cells.Length != Columns.Length)
        {
            throw new ArgumentException($"a row needs {Columns.Length} cells, not {cells.Length}");
        }
        rows = [.. rows, cells];
    }
}

static class TableExtensions
{
    extension(Table table)
    {
        public int Count => table.RowCount;

        public string[] this[int row] => table.GetRow(row);

        public string this[int row, string column]
        {
            get => table.GetCell(row, table.ColumnIndex(column));
            set => table.SetCell(row, table.ColumnIndex(column), value);
        }

        public Table Slice(int start, int length)
        {
            Table part = new Table(table.Columns);
            for (int row = start; row < start + length; row++) part.AddRow(table.GetRow(row));
            return part;
        }

        public int ColumnIndex(string column)
        {
            for (int i = 0; i < table.Columns.Length; i++)
            {
                if (table.Columns[i] == column) return i;
            }
            throw new ArgumentException($"no column '{column}'", nameof(column));
        }

        public int[] Widths
        {
            get
            {
                int[] widths = new int[table.Columns.Length];
                for (int c = 0; c < widths.Length; c++)
                {
                    widths[c] = table.Columns[c].Length;
                    for (int r = 0; r < table.RowCount; r++)
                    {
                        widths[c] = Math.Max(widths[c], table.GetCell(r, c).Length);
                    }
                }
                return widths;
            }
        }

        public string Render()
        {
            int[] widths = table.Widths;
            string text = FormatRow(table.Columns, widths);
            string rule = "";
            foreach (int width in widths) rule += "+" + new string('-', width + 2);
            text += "\n" + rule + "+";
            for (int r = 0; r < table.RowCount; r++) text += "\n" + FormatRow(table.GetRow(r), widths);
            return text;
        }

        public void operator +=(string[] cells) => table.AddRow(cells);
    }

    extension(Table)
    {
        public static Table Parse(string csv)
        {
            string[] lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            Table table = new Table(lines[0].Split(','));
            for (int i = 1; i < lines.Length; i++) table.AddRow(lines[i].Split(','));
            return table;
        }

        public static Table operator +(Table first, Table second)
        {
            if (first.Columns.Length != second.Columns.Length)
            {
                throw new ArgumentException("the tables have different numbers of columns");
            }
            Table result = first[..];
            for (int r = 0; r < second.RowCount; r++) result += second.GetRow(r);
            return result;
        }
    }

    // Widths and the row format are shared by Render
    private static string FormatRow(string[] cells, int[] widths)
    {
        string text = "";
        for (int c = 0; c < cells.Length; c++) text += $"| {cells[c].PadRight(widths[c])} ";
        return text + "|";
    }

    extension(int[] values)
    {
        public int Largest()
        {
            int max = values[0];
            foreach (int value in values) max = Math.Max(max, value);
            return max;
        }
    }
}
