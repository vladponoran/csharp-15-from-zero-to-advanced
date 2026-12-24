// Listing A.2: familiar code, unexpected results
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine($"Division:  -7 / 2 = {-7 / 2}, -7 % 2 = {-7 % 2}");

string first = "hello";
string second = string.Concat("hel", "lo");
bool sameObject = ReferenceEquals(first, second);
Console.WriteLine($"Strings:   equal: {first == second}, same object: {sameObject}");

PointStruct original = new() { X = 1 };
PointStruct copy = original;
copy.X = 10;
Console.WriteLine($"Struct:    original.X = {original.X}, copy.X = {copy.X}");

PointClass one = new() { X = 1 };
PointClass two = one;
two.X = 10;
Console.WriteLine($"Class:     one.X = {one.X}, two.X = {two.X}");

double[] halves = [1.5, 2.5, 3.5];
Console.WriteLine($"Rounding:  {string.Join(' ', halves.Select(h => Math.Round(h)))}");
Console.WriteLine($"Emoji:     \"😀\".Length = {"😀".Length}");
Console.WriteLine($"Character: 'a' + 1 = {'a' + 1}, as a char: {(char)('a' + 1)}");

List<Func<int>> fromFor = [];
for (int i = 0; i < 3; i++)
{
    fromFor.Add(() => i);
}

List<Func<int>> fromForeach = [];
foreach (int i in new[] { 0, 1, 2 })
{
    fromForeach.Add(() => i);
}

Console.WriteLine($"Lambdas:   for: {Run(fromFor)}, foreach: {Run(fromForeach)}");

static string Run(List<Func<int>> list) => string.Join(' ', list.Select(f => f()));

struct PointStruct
{
    public int X;
}

class PointClass
{
    public int X;
}
