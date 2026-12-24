// Listing 23.34: extension operators never replace an existing operator
int[] a = [1, 2];
int[] b = [1, 2];
Console.WriteLine($"a == b:            {a == b}");          // built-in reference equality, not the extension
Console.WriteLine($"1 + 2:             {1 + 2}");           // built-in addition, not the extension
Console.WriteLine($"op_Equality(a, b): {ExtensionOperators.op_Equality(a, b)}");   // the extension, called directly

static class ExtensionOperators
{
    extension(int[])
    {
        public static bool operator ==(int[] left, int[] right) => left.Length == right.Length;
        public static bool operator !=(int[] left, int[] right) => left.Length != right.Length;
    }

    extension(int)
    {
        public static int operator +(int left, int right) => 0;
    }
}
