// Listing 29.1: a delegate type, three methods that match it, and a method that takes one
int[] values = [3, -1, 4];

Transform twice = Double;                     // a method group converted to a delegate
Transform square = new Transform(Square);     // the long form, with new
Print("double", Apply(values, twice));
Print("square", Apply(values, square));
Print("negate", Apply(values, Negate));       // the conversion happens at the call

Console.WriteLine($"twice(21) = {twice(21)}, twice.Invoke(21) = {twice.Invoke(21)}");

twice = Negate;                               // a delegate variable can point elsewhere later
Console.WriteLine($"twice(21) now = {twice(21)}");

static int[] Apply(int[] source, Transform transform)
{
    int[] result = new int[source.Length];
    for (int i = 0; i < source.Length; i++)
    {
        result[i] = transform(source[i]);     // calls whatever method the caller chose
    }
    return result;
}

static int Double(int value) => value * 2;
static int Square(int value) => value * value;
static int Negate(int value) => -value;
static void Print(string label, int[] numbers) => Console.WriteLine($"{label,-7}{string.Join(", ", numbers)}");

delegate int Transform(int value);            // a type: "a method that takes an int and returns an int"
