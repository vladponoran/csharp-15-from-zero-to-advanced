// Listing 3.6: returning an exit code
if (args.Length == 0)
{
    Console.WriteLine("Usage: listing-3-6 <name>");
    return 1;
}

Console.WriteLine($"Hello, {args[0]}!");
return 0;
