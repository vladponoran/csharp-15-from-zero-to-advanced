// Listing 2.2: HelloApp, reading command-line arguments
string name = args.Length > 0 ? args[0] : "stranger";
Console.WriteLine($"Hello, {name}!");
Console.WriteLine($"You passed {args.Length} argument(s).");
