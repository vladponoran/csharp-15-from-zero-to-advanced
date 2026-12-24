// Listing 20.21: arrays of tuples instead of parallel arrays
(string Name, int Score)[] results = [("Ana", 87), ("Ion", 92), ("Maria", 78), ("Dan", 92)];

foreach (var (name, score) in results)
{
    Console.WriteLine($"{name,-6} {score,3}");
}

(string Name, int Score) best = results[0];
foreach ((string Name, int Score) r in results)
{
    if (r.Score > best.Score)
    {
        best = r;
    }
}
Console.WriteLine($"best: {best.Name} with {best.Score}");

results[2].Score += 10;                           // array elements are variables
Console.WriteLine($"Maria after the bonus: {results[2]}");

(string Name, int Score)[] copy = [.. results];
copy[0].Score = 0;                                // a tuple is a value: the copy is independent
Console.WriteLine($"results[0] = {results[0]}, copy[0] = {copy[0]}");

(string Name, (int Min, int Max) Range)[] limits = [("temp", (-10, 40)), ("humidity", (20, 80))];
foreach (var (sensor, (min, max)) in limits)
{
    Console.WriteLine($"{sensor}: {min}..{max}");
}
