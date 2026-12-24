// Listing 52.10: the class around the tables
using System.Globalization;

public class Archive
{
    private readonly List<union> unions =
        [new union(1, "Weavers", 19.99), new union(2, "Smiths", 4.35), new union(3, "Potters", 1.23), new union(4, "Coopers", 12.5)];
    private readonly List<payment> payments = [new payment(1, "19.99"), new payment(2, "4.35"), new payment(3, "1.23")];
    private readonly List<closed> closures = [new closed(4, "moved away")];

    public IEnumerable<union> Active() => unions.Where(u => Closure(u.Id) is null);

    public closed? Closure(int id) => closures.Find(c => c.UnionId == id);

    public decimal Paid(int id) =>
        payments.Where(p => p.UnionId == id).Sum(p => decimal.Parse(p.Amount, CultureInfo.InvariantCulture));

    public union Get(int id) => unions.Single(u => u.Id == id);
}
