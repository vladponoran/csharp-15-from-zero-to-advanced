// Listing 12.19: the cost of exceptions: Parse with catch versus TryParse
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] inputs = new string[100_000];
for (int i = 0; i < inputs.Length; i++)
{
    inputs[i] = i % 2 == 0 ? i.ToString() : $"#{i}";   // half of the inputs are invalid
}

for (int round = 1; round <= 2; round++)
{
    Stopwatch watch = Stopwatch.StartNew();
    int validWithCatch = 0;
    foreach (string text in inputs)
    {
        try
        {
            int.Parse(text);
            validWithCatch++;
        }
        catch (FormatException)
        {
        }
    }
    double catchMs = watch.Elapsed.TotalMilliseconds;

    watch.Restart();
    int validWithTry = 0;
    foreach (string text in inputs)
    {
        if (int.TryParse(text, out _))
        {
            validWithTry++;
        }
    }
    double tryMs = watch.Elapsed.TotalMilliseconds;

    Console.WriteLine($"round {round}: valid {validWithCatch} and {validWithTry}; Parse + catch is about {catchMs / tryMs:F0} times slower than TryParse");
}

// When nothing is thrown, a try block costs almost nothing
string[] valid = new string[100_000];
for (int i = 0; i < valid.Length; i++)
{
    valid[i] = i.ToString();
}
for (int round = 1; round <= 2; round++)
{
    Stopwatch watch = Stopwatch.StartNew();
    long sumWithTry = 0;
    foreach (string text in valid)
    {
        try
        {
            sumWithTry += int.Parse(text);
        }
        catch (FormatException)
        {
        }
    }
    double withTryMs = watch.Elapsed.TotalMilliseconds;

    watch.Restart();
    long sumWithoutTry = 0;
    foreach (string text in valid)
    {
        sumWithoutTry += int.Parse(text);
    }
    double withoutTryMs = watch.Elapsed.TotalMilliseconds;

    Console.WriteLine($"valid round {round}: sums equal: {sumWithTry == sumWithoutTry}; with try / without try = {withTryMs / withoutTryMs:F2}");
}
