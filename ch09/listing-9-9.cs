// Listing 9.9: method overloading
// Overloads must be members of a type, so this listing uses the Main method form of Chapter 3.
internal class Program
{
    private static void Main()
    {
        Show(5);              // int: exact match
        Show(5L);             // long: exact match
        Show(5.0);            // double: exact match
        Show(5f);             // float: no Show(float); float -> double is the best conversion
        Show('A');            // char: no Show(char); char -> int is the best conversion
        Show((byte)3);        // byte: byte -> int is better than byte -> long or double
        Show(3_000_000_000);  // the literal does not fit in an int, so it is a uint; uint -> long is the best conversion
        Show("five");         // string: exact match
        Show(null);           // null converts to string and to object; string is more specific
        Show(5m);             // decimal: no implicit conversion to double, so object is chosen
        Show(true);           // bool: only object fits

        Console.WriteLine(Area(3));
        Console.WriteLine(Area(3, 4));
    }

    private static void Show(int value) => Console.WriteLine($"Show(int {value})");
    private static void Show(long value) => Console.WriteLine($"Show(long {value})");
    private static void Show(double value) => Console.WriteLine($"Show(double {value})");
    private static void Show(string? value) => Console.WriteLine($"Show(string {value ?? "null"})");
    private static void Show(object? value) => Console.WriteLine($"Show(object {value})");

    // Same name, different number of parameters
    private static string Area(int side) => $"square {side}: {side * side}";
    private static string Area(int width, int height) => $"rectangle {width} x {height}: {width * height}";
}
