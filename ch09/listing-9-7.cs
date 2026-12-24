// Listing 9.7: ref locals, ref returns and ref conditional expressions
int[] temperatures = [12, 31, 7, 25];

ref int second = ref temperatures[1];       // a ref local: another name for the element
second = 30;
Console.WriteLine($"temperatures[1] = {temperatures[1]}");

ref int highest = ref Largest(temperatures); // a ref return, stored in a ref local
highest -= 100;
Console.WriteLine($"after highest -= 100: {string.Join(", ", temperatures)}");

int copy = Largest(temperatures);            // without ref: an ordinary copy
copy = 0;
Console.WriteLine($"after copy = 0:       {string.Join(", ", temperatures)}");

Largest(temperatures) = 1000;                // a ref return can be assigned directly
Console.WriteLine($"after Largest(...) = 1000: {string.Join(", ", temperatures)}");

int a = 3, b = 9;
ref int larger = ref (a > b ? ref a : ref b); // a ref conditional expression
larger = 0;
Console.WriteLine($"after larger = 0: a = {a}, b = {b}");

larger = ref a;                              // ref reassignment: larger now refers to a
larger = 42;
Console.WriteLine($"after larger = ref a; larger = 42: a = {a}, b = {b}");

int[] readings = [1, 2, 3];
ref int first = ref readings[0];             // an alias for an element of this array
readings = [10, 20, 30];                     // the variable now refers to a new array
first = 99;                                  // changes the old array, which only first still reaches
Console.WriteLine($"readings[0] = {readings[0]}, first = {first}");

static ref int Largest(int[] values)
{
    int index = 0;
    for (int i = 1; i < values.Length; i++)
    {
        if (values[i] > values[index])
        {
            index = i;
        }
    }
    return ref values[index];                // a reference to the element, not its value
}
