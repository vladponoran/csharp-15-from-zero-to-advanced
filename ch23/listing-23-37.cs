// Listing 23.37: extension operators that the compiler refuses (build only)
Console.WriteLine("ok");

struct Point { public int X; }

static class Refused
{
    extension(int[])
    {
        public static int operator *(int a, int b) => a * b;           // CS9319: no int[] operand
        public static bool operator true(int[] values) => true;        // CS0216: false is missing
        public static implicit operator int[](int value) => [value];   // CS9282: no conversions
    }

    extension(Point point)
    {
        public void operator +=(int amount) => point.X += amount;      // CS9322: needs ref Point
    }
}
