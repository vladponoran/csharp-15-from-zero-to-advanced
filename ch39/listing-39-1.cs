// Listing 39.1: four tasks add to the same variable, and additions get lost
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Tasks = 4, Each = 1_000_000;

int alone = 0;
for (int i = 0; i < Tasks * Each; i++)
{
    alone++;
}
Console.WriteLine($"one flow:   {alone,9:N0}");

for (int attempt = 1; attempt <= 3; attempt++)
{
    int shared = 0;
    var running = new List<Task>();
    for (int t = 0; t < Tasks; t++)
    {
        running.Add(Task.Run(() =>
        {
            for (int i = 0; i < Each; i++)
            {
                shared++;                                      // the same variable for all four tasks
            }
        }));
    }
    await Task.WhenAll(running);
    Console.WriteLine($"four tasks: {shared,9:N0}, lost: {Tasks * Each - shared:N0}");
}
