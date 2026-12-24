// Listing 10.9: copying arrays: Clone, overlapping copies, shallow copies, covariance
int[] source = [1, 2, 3, 4, 5];
int[] cloned = (int[])source.Clone();               // a new array with the same elements
cloned[0] = 99;
Console.WriteLine($"source[0] = {source[0]}, cloned[0] = {cloned[0]}");

int[] shift = [1, 2, 3, 4, 5];
Array.Copy(shift, 0, shift, 1, 4);                  // overlapping: copied as if through a buffer
Console.WriteLine($"shifted right: {string.Join(", ", shift)}");

int[][] rows = [[1, 2], [3, 4]];
int[][] shallow = (int[][])rows.Clone();            // copies the references to the rows
shallow[0][0] = 100;                                // the row is shared
shallow[1] = [7, 7];                                // replacing a row affects only the copy
Console.WriteLine($"rows[0][0] = {rows[0][0]}, rows[1][0] = {rows[1][0]}, shallow[1][0] = {shallow[1][0]}");

int[][] deep = new int[rows.Length][];
for (int i = 0; i < rows.Length; i++)
{
    deep[i] = (int[])rows[i].Clone();               // a deep copy clones every row
}
deep[0][0] = -1;
Console.WriteLine($"after changing deep: rows[0][0] = {rows[0][0]}");

string[] texts = ["a", "b"];
object[] objects = texts;                           // allowed: array covariance
Console.WriteLine($"objects[0] = {objects[0]}, objects is {objects.GetType().Name}");
try
{
    objects[1] = 42;                                // compiles, but the array holds strings
}
catch (ArrayTypeMismatchException e)
{
    Console.WriteLine($"ArrayTypeMismatchException: {e.Message}");
}
