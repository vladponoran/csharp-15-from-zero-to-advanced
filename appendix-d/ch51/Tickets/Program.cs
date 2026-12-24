using System.Globalization;

var office = new Office();
office.Sell("ana", 2);
office.Sell("ION", 1);
Console.WriteLine(office.Report());
Console.WriteLine(office.IsRegular("Ana") ? "Ana is a regular customer" : "Ana is new");

public class Office
{
    private readonly Dictionary<string, int> sold = new(StringComparer.OrdinalIgnoreCase);

    public void Sell(string customer, int tickets)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(tickets, 1);
        sold[customer] = sold.GetValueOrDefault(customer) + tickets;
    }

    public bool IsRegular(string customer) => sold.ContainsKey(customer);

    public string Report() => string.Join("; ", sold.Select(pair => string.Create(CultureInfo.InvariantCulture, $"{pair.Key}: {pair.Value}")));
}
