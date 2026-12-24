// Listing 3.16: everything the program knows about how it was started
Console.WriteLine($"args.Length = {args.Length}");
for (int i = 0; i < args.Length; i++)
{
    Console.WriteLine($"args[{i}] = \"{args[i]}\"");
}

string[] all = Environment.GetCommandLineArgs();
Console.WriteLine($"GetCommandLineArgs().Length = {all.Length}");
Console.WriteLine($"First element ends with: {Path.GetFileName(all[0])}");
