// Listing 28.20: a lazy sequence does its work again every time it is walked
IEnumerable<int> prices = PriceService.Prices(["Dune", "Emma", "Walden"]);
Console.WriteLine($"first walk:  {string.Join(", ", prices)}");
Console.WriteLine($"second walk: {string.Join(", ", prices)}");
Console.WriteLine($"lookups so far: {PriceService.Lookups}");

Console.WriteLine($"Report over the lazy sequence:   {Report(prices)}");
Console.WriteLine($"lookups so far: {PriceService.Lookups}");

List<int> fixedPrices = [.. prices];                     // walk once, keep the results
Console.WriteLine($"Report over a materialized list: {Report(fixedPrices)}");
Console.WriteLine($"Report again:                    {Report(fixedPrices)}");
Console.WriteLine($"lookups so far: {PriceService.Lookups}");

static string Report(IEnumerable<int> values)            // walks its argument twice
{
    int count = 0, total = 0;
    foreach (int value in values) count++;
    foreach (int value in values) total += value;
    return $"{count} prices, total {total}";
}

static class PriceService
{
    private static readonly Random random = new(2027);  // a fixed seed: the same numbers on every run

    public static int Lookups { get; private set; }

    public static IEnumerable<int> Prices(string[] titles)
    {
        foreach (string title in titles)
        {
            Lookups++;                                   // imagine a slow call to a price service
            yield return random.Next(5, 30);
        }
    }
}
