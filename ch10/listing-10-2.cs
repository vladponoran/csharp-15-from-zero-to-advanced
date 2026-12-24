// Listing 10.2: arrays are reference types: assignment, comparison, copying, resizing
int[] original = [1, 2, 3];
int[] alias = original;                           // copies the reference, not the array
alias[0] = 100;
Console.WriteLine($"original[0] = {original[0]} (changed through alias)");

int[] same = [100, 2, 3];
Console.WriteLine($"original == alias: {original == alias}, original == same: {original == same}");
Console.WriteLine($"same contents: {SameContents(original, same)}");

int[] copy = new int[original.Length];
Array.Copy(original, copy, original.Length);      // copies the elements into another array
copy[0] = 1;
Console.WriteLine($"after changing copy: original[0] = {original[0]}, copy[0] = {copy[0]}");

int[] bigger = new int[5];
original.CopyTo(bigger, 2);                       // copies into bigger, starting at index 2
Console.WriteLine($"bigger: {string.Join(", ", bigger)}");

int[] data = [7, 8, 9];
int[] before = data;
Array.Resize(ref data, 5);                        // creates a new array of length 5
Console.WriteLine($"data: {string.Join(", ", data)}; before: {string.Join(", ", before)}");
Console.WriteLine($"data and before are the same array: {data == before}");

static bool SameContents(int[] a, int[] b)
{
    if (a.Length != b.Length)
    {
        return false;
    }
    for (int i = 0; i < a.Length; i++)
    {
        if (a[i] != b[i])
        {
            return false;
        }
    }
    return true;
}
