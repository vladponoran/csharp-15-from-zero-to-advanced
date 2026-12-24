// Listing 20.9: with expressions on structs
Size a4 = new Size { Width = 210, Height = 297 };
Size landscape = a4 with { Width = a4.Height, Height = a4.Width };
Console.WriteLine($"{a4} -> {landscape}");

Cursor cursor = new Cursor { Line = 4, Column = 12 };
Cursor next = cursor with { Line = cursor.Line + 1 };
next.Column = 1;                                 // a mutable struct: fields can change later
Console.WriteLine($"cursor ({cursor.Line}, {cursor.Column}), next ({next.Line}, {next.Column})");

Size[] sheets = [a4, new Size { Width = 148, Height = 210 }];
sheets[1] = sheets[1] with { Height = 200 };      // replace the element with a modified copy
Console.WriteLine($"{sheets[0]}, {sheets[1]}");

readonly struct Size
{
    public int Width { get; init; }
    public int Height { get; init; }

    public override string ToString() => $"{Width}x{Height}";
}

struct Cursor
{
    public int Line;
    public int Column;
}
