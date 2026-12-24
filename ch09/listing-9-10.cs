// Listing 9.10: how the compiler chooses between overloads
internal class Program
{
    private static void Main()
    {
        Greet("Ana");                 // both fit; the one that needs no default value wins
        Greet("Ana", "Hi");

        Total(1, 2);                  // Total(int, int) beats the params form
        Total(1, 2, 3);               // only the params form fits three arguments
        Total([4, 5]);                // an array: the params method in its normal form

        int n = 10;
        Change(n);                    // by value
        Change(ref n);                // by reference: a different overload
        Console.WriteLine($"n = {n}");

        Mix(1, 2.0);                  // (int, double) is an exact match
        Mix(1.0, 2);                  // (double, int) is an exact match
        // Mix(1, 2);                 // error CS0121: the call is ambiguous
        Mix(1, (double)2);            // a cast resolves the ambiguity
    }

    private static void Greet(string name) => Console.WriteLine($"Greet(name): Hello, {name}");
    private static void Greet(string name, string greeting = "Hello") => Console.WriteLine($"Greet(name, greeting): {greeting}, {name}");

    private static void Total(int a, int b) => Console.WriteLine($"Total(int, int) = {a + b}");
    private static void Total(params int[] values)
    {
        int sum = 0;
        foreach (int v in values)
        {
            sum += v;
        }
        Console.WriteLine($"Total(params int[]) with {values.Length} values = {sum}");
    }

    private static void Change(int value) { value = 0; Console.WriteLine("Change(int)"); }
    private static void Change(ref int value) { value = 0; Console.WriteLine("Change(ref int)"); }

    private static void Mix(int a, double b) => Console.WriteLine($"Mix(int, double)");
    private static void Mix(double a, int b) => Console.WriteLine($"Mix(double, int)");
}
