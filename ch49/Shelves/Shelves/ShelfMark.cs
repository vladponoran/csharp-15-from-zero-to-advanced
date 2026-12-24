using System.Globalization;

namespace Shelves;

// Where a book stands: a room, a shelf, and three letters of the author, as in "B 12 HER"
public readonly record struct ShelfMark(char Room, int Shelf, string Letters) : IComparable<ShelfMark>
{
    public static bool TryParse(string? text, out ShelfMark mark)
    {
        mark = default;
        if (text?.Split(' ') is not [[>= 'A' and <= 'Z' and var room], var shelf, { Length: 3 } letters])
        {
            return false;
        }
        if (!int.TryParse(shelf, CultureInfo.InvariantCulture, out int number))
        {
            return false;
        }
        if (!letters.All(char.IsAsciiLetterUpper))
        {
            return false;
        }
        mark = new ShelfMark(room, number, letters);
        return true;
    }

    public static ShelfMark Parse(string text) =>
        TryParse(text, out ShelfMark mark) ? mark : throw new FormatException($"'{text}' is not a shelf mark");

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Room} {Shelf} {Letters}");

    public int CompareTo(ShelfMark other)
    {
        int result = Room.CompareTo(other.Room);
        if (result == 0)
        {
            result = Shelf.CompareTo(other.Shelf);
        }
        if (result == 0)
        {
            result = string.CompareOrdinal(Letters, other.Letters);
        }
        return result;
    }
}
