// Listing 5.16: checked and unchecked
int max = int.MaxValue;

int wrapped = unchecked(max + 1);
Console.WriteLine($"unchecked(max + 1) = {wrapped}");

try
{
    int bad = checked(max + 1);
    Console.WriteLine(bad);
}
catch (OverflowException e)
{
    Console.WriteLine($"checked(max + 1): {e.Message}");
}

checked
{
    try
    {
        long big = 3_000_000_000;
        int small = (int)big;
        Console.WriteLine(small);
    }
    catch (OverflowException e)
    {
        Console.WriteLine($"checked block, (int)3000000000: {e.Message}");
    }
}

uint hash = 2166136261;
foreach (char c in "abc")
{
    hash = unchecked((hash ^ c) * 16777619);
}
Console.WriteLine($"FNV-1a hash of \"abc\": {hash}");
