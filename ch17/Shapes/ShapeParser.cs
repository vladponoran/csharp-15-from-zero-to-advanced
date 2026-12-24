using System.Globalization;

namespace Shapes;

// Turns a line such as "rectangle 3 4" into a Shape
public static class ShapeParser
{
    public static Shape Parse(string line)
    {
        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            throw new ShapeException("The line is empty.");
        }

        string kind = words[0].ToLowerInvariant();
        return kind switch
        {
            "circle" => new Circle(Number(words, 1, 1)),
            "rectangle" => new Rectangle(Number(words, 1, 2), Number(words, 2, 2)),
            "square" => new Square(Number(words, 1, 1)),
            "triangle" => new Triangle(Number(words, 1, 3), Number(words, 2, 3), Number(words, 3, 3)),
            _ => throw new ShapeException($"Unknown shape '{words[0]}'."),
        };
    }

    // Reads the number at the given position and checks that the line has exactly 'expected' numbers
    private static double Number(string[] words, int position, int expected)
    {
        if (words.Length - 1 != expected)
        {
            throw new ShapeException($"A {words[0]} needs {expected} number(s), not {words.Length - 1}.");
        }

        try
        {
            // Float: digits, sign, decimal point and exponent, but no thousands separators
            return double.Parse(words[position], NumberStyles.Float, CultureInfo.InvariantCulture);
        }
        catch (FormatException e)
        {
            throw new ShapeException($"'{words[position]}' is not a number.", e);
        }
    }
}
