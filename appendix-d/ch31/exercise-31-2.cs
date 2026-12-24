// Exercise 31.2: predicting a deferred query, and a method that enumerates its argument twice
int reads = 0;
int[] raw = [21, -999, 23, 22, 40];

IEnumerable<int> readings = raw.Select(r =>
{
    reads++;
    Console.WriteLine($"  sensor read: {r}");
    return r;
});
IEnumerable<int> valid = readings.Where(r => r > -100 && r < 35);
Console.WriteLine("query defined");

Report(valid);
Console.WriteLine($"Report caused {reads} sensor reads for {raw.Length} readings");

reads = 0;
List<int> once = valid.ToList();
Report(once);
Console.WriteLine($"with ToList: {reads} sensor reads");

reads = 0;
ReportOnce(valid);
Console.WriteLine($"ReportOnce: {reads} sensor reads");

// Enumerates its argument twice: once to count, once to list
static void Report(IEnumerable<int> values)
{
    Console.WriteLine($"{values.Count()} valid readings:");
    foreach (int v in values)
    {
        Console.WriteLine($"  {v}");
    }
}

// Materializes once, then works on the list
static void ReportOnce(IEnumerable<int> values)
{
    List<int> list = values.ToList();
    Console.WriteLine($"{list.Count} valid readings: {string.Join(" ", list)}");
}
