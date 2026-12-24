// Listing 5.3: the edge cases of integer arithmetic
int min = int.MinValue;
int minusOne = -1;

Console.WriteLine($"int.MinValue = {min}");
Console.WriteLine($"-int.MinValue = {-min}");

try
{
    Console.WriteLine(min / minusOne);
}
catch (OverflowException e)
{
    Console.WriteLine($"int.MinValue / -1: {e.Message}");
}

try
{
    Console.WriteLine(min % minusOne);
}
catch (OverflowException e)
{
    Console.WriteLine($"int.MinValue % -1: {e.Message}");
}

try
{
    Console.WriteLine(Math.Abs(min));
}
catch (OverflowException e)
{
    Console.WriteLine($"Math.Abs(int.MinValue): {e.Message}");
}
