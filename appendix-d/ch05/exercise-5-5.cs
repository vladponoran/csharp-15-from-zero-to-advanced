// Exercise 5.5 (solution): safe reading
Console.Write("Type a whole number: ");
string? text = Console.ReadLine();

if (int.TryParse(text, out int number))
{
    long square = (long)number * number;
    Console.WriteLine($"You typed the number {number}, and its square is {square}");
}
else
{
    Console.WriteLine("That was not a whole number");
}
