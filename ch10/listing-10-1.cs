// Listing 10.1: creating arrays and reading their elements
int[] counts = new int[4];                         // four elements, all 0
string[] names = new string[3];                    // three elements, all null
bool[] flags = new bool[2];                        // false, false
char[] letters = new char[2];                      // '\0', '\0'
Console.WriteLine($"counts: {counts[0]} {counts[1]} {counts[2]} {counts[3]}, Length = {counts.Length}");
Console.WriteLine($"names[0] is null: {names[0] is null}, flags[1] = {flags[1]}, (int)letters[0] = {(int)letters[0]}");

int[] primes = new int[] { 2, 3, 5, 7, 11 };       // size from the initializer
int[] squares = { 1, 4, 9, 16 };                   // the short form, only in a declaration
int[] evens = [2, 4, 6];                           // a collection expression (section 10.5)
var mixed = new[] { 1, 2, 3 };                     // element type inferred: int[]
Console.WriteLine($"primes: Length {primes.Length}, first {primes[0]}, last {primes[primes.Length - 1]}");
Console.WriteLine($"squares[2] = {squares[2]}, evens[1] = {evens[1]}, mixed is {mixed.GetType().Name}");

counts[2] = 42;                                    // elements are variables
counts[2]++;
Console.WriteLine($"counts[2] = {counts[2]}");

int size = 3;
double[] measurements = new double[size * 2];      // the size can be computed at run time
Console.WriteLine($"measurements.Length = {measurements.Length}");

int[] empty = new int[0];
Console.WriteLine($"empty.Length = {empty.Length}");

try
{
    Console.WriteLine(primes[5]);
}
catch (IndexOutOfRangeException e)
{
    Console.WriteLine($"primes[5]: {e.Message}");
}

try
{
    int[] negative = new int[size - 4];
}
catch (OverflowException e)
{
    Console.WriteLine($"new int[-1]: {e.GetType().Name}: {e.Message}");
}
