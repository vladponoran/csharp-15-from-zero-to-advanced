var office = new Office();
office.Sell("ana", 2);
office.Sell("ION", 1);
Console.WriteLine(office.Report());
Console.WriteLine(office.IsRegular("Ana") ? "Ana is a regular customer" : "Ana is new");

public class Office
{
    private Dictionary<string, int> sold = new Dictionary<string, int>();

    public void Sell(string customer, int tickets)
    {
        if (tickets < 1)
            throw new ArgumentException("tickets", "at least one ticket");
        customer.ToUpperInvariant();
        if (sold.ContainsKey(customer))
        {
            sold[customer] += tickets;
        }
        else
        {
            sold[customer] = tickets;
        }
    }

    public bool IsRegular(string customer) => sold.Keys.Count(name => name.ToLower() == customer.ToLower()) > 0;

    public string Report()
    {
        string text = "";
        foreach (var pair in sold)
        {
            text += string.Format("{0}: {1}; ", pair.Key, pair.Value);
        }
        return text;
    }
}
