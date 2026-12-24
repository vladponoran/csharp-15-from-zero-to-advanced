// Exercise 4.2 (solution): seconds in 100 years
int years = 100;

int secondsInt = years * 365 * 24 * 60 * 60;
long secondsLong = (long)years * 365 * 24 * 60 * 60;
Console.WriteLine($"int:  {secondsInt}");
Console.WriteLine($"long: {secondsLong}");

try
{
    int checkedSeconds = checked(years * 365 * 24 * 60 * 60);
    Console.WriteLine($"checked: {checkedSeconds}");
}
catch (OverflowException e)
{
    Console.WriteLine($"checked: {e.Message}");
}
