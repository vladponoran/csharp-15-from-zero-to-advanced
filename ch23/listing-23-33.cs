// Listing 23.33: operators for arrays, declared as extension operators
int[] first = [1, 2, 3];
int[] second = [10, 20];

int[] joined = first + second;                   // concatenation
int[] negated = -first;                          // unary minus
int[] scaled = first * 3;                        // array times number
int[] scaledLeft = 3 * first;                    // number times array: a second operator
Console.WriteLine($"first + second: [{string.Join(", ", joined)}]");
Console.WriteLine($"-first:         [{string.Join(", ", negated)}]");
Console.WriteLine($"first * 3:      [{string.Join(", ", scaled)}]");
Console.WriteLine($"3 * first:      [{string.Join(", ", scaledLeft)}]");

int[] growing = [1];
growing += [2, 3];                               // += uses the extension +
growing += growing;
Console.WriteLine($"growing:        [{string.Join(", ", growing)}]");

static class ArrayOperators
{
    // Operators are static: the receiver needs no name
    extension(int[])
    {
        public static int[] operator +(int[] left, int[] right) => [.. left, .. right];

        public static int[] operator -(int[] values)
        {
            int[] result = new int[values.Length];
            for (int i = 0; i < values.Length; i++) result[i] = -values[i];
            return result;
        }

        public static int[] operator *(int[] values, int factor)
        {
            int[] result = new int[values.Length];
            for (int i = 0; i < values.Length; i++) result[i] = values[i] * factor;
            return result;
        }

        public static int[] operator *(int factor, int[] values) => values * factor;
    }
}
