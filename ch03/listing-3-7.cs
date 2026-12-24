// Listing 3.7: await in top-level statements
Console.WriteLine("Waiting half a second...");
await Task.Delay(500);
Console.WriteLine("Done.");
