// Listing 9.11: overload resolution with constants and with in parameters
internal class Program
{
    private static void Main()
    {
        Show(5);              // a constant 5 fits in a byte: Show(byte) wins
        Show(300);            // 300 does not fit in a byte: Show(long)
        int five = 5;
        Show(five);           // a variable of type int never converts to byte: Show(long)
        Show((short)5);       // a short converts to long, not to byte: Show(long)

        int x = 7;
        Read(x);              // without a modifier: the value overload
        Read(in x);           // with in: the in overload
        Read(42);             // a literal: the value overload
    }

    private static void Show(byte value) => Console.WriteLine($"Show(byte {value})");
    private static void Show(long value) => Console.WriteLine($"Show(long {value})");

    private static void Read(int value) => Console.WriteLine($"Read(int {value})");
    private static void Read(in int value) => Console.WriteLine($"Read(in int {value})");
}
