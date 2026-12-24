// Listing 5.6: short-circuit evaluation
Console.WriteLine("false && Check(1):");
bool r1 = false && Check(1);
Console.WriteLine($"  result {r1}");

Console.WriteLine("true || Check(2):");
bool r2 = true || Check(2);
Console.WriteLine($"  result {r2}");

Console.WriteLine("false & Check(3):");
bool r3 = false & Check(3);
Console.WriteLine($"  result {r3}");

string? name = null;
if (name != null && name.Length > 3)
{
    Console.WriteLine("long name");
}
else
{
    Console.WriteLine("no name, and no crash");
}

static bool Check(int n)
{
    Console.WriteLine($"  Check({n}) was called");
    return true;
}
