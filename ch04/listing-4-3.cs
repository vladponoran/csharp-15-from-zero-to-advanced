// Listing 4.3: integer overflow wraps around
int max = int.MaxValue;
int next = max + 1;
Console.WriteLine($"int.MaxValue     = {max}");
Console.WriteLine($"int.MaxValue + 1 = {next}");

byte small = 250;
small += 10;
Console.WriteLine($"(byte)250 + 10   = {small}");

long big = (long)max + 1;
Console.WriteLine($"as long          = {big}");

try
{
    int safe = checked(max + 1);
    Console.WriteLine(safe);
}
catch (OverflowException e)
{
    Console.WriteLine($"checked: {e.Message}");
}
