// Exercise 3.3 (solution): three exit codes
if (args.Length == 0)
{
    Console.WriteLine("Usage: exercise-3-3 <name>");
    return 1;
}

if (args.Length > 1)
{
    Console.WriteLine("Too many arguments.");
    return 2;
}

Console.WriteLine($"Hello, {args[0]}!");
return 0;
