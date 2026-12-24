// Exercise 15.1: order numbers from a static counter
Order a = new Order("Ana");
Order b = new Order("Bogdan");
Order c = new Order("Carmen");
Console.WriteLine(a.Describe());
Console.WriteLine(b.Describe());
Console.WriteLine(c.Describe());
Console.WriteLine($"orders created: {Order.Created}, next number: {Order.PeekNextNumber()}");

Order.StartNewYear(2027);
Order d = new Order("Dan");
Console.WriteLine(d.Describe());
Console.WriteLine($"orders created: {Order.Created}, next number: {Order.PeekNextNumber()}");

class Order
{
    private static int year = 2026;
    private static int nextSequence = 1;

    public Order(string customer)
    {
        Number = FormatNumber(year, nextSequence);
        nextSequence++;
        Created++;
        Customer = customer;
    }

    public static int Created { get; private set; }

    public string Number { get; }
    public string Customer { get; }

    public static string PeekNextNumber() => FormatNumber(year, nextSequence);

    public static void StartNewYear(int newYear)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(newYear, year);
        year = newYear;
        nextSequence = 1;
    }

    public string Describe() => $"{Number} for {Customer}";

    private static string FormatNumber(int year, int sequence) => $"ORD-{year}-{sequence:D4}";
}
