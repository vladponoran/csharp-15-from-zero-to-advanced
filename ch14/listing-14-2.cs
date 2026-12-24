// Listing 14.2: read-only, write-only and computed properties, and accessor accessibility
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Order order = new Order("A-17");
order.AddLine(3, 12.50m);
order.AddLine(1, 40.00m);
Console.WriteLine($"{order.Number}: {order.LineCount} lines, total {order.Total:F2}, empty: {order.IsEmpty}");

order.Note = "deliver after 5 PM";                   // write-only: can be set, never read back
order.Print();

order.Status = "shipped";                           // public set accessor
Console.WriteLine($"status: {order.Status}");

class Order
{
    private readonly string number;
    private int lineCount;
    private decimal total;
    private string status = "new";
    private string note = "";

    public Order(string number)
    {
        this.number = number;
    }

    public string Number                            // read-only: a get accessor only
    {
        get { return number; }
    }

    public int LineCount                            // public get, private set
    {
        get => lineCount;
        private set => lineCount = value;
    }

    public decimal Total => total;                  // expression-bodied read-only property

    public bool IsEmpty => LineCount == 0;          // computed from another property

    public string Status
    {
        get => status;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            status = value.Trim().ToLowerInvariant();
        }
    }

    public string Note                              // write-only: rare, shown for completeness
    {
        set => note = value;
    }

    public void AddLine(int quantity, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        total += quantity * price;
        LineCount++;                                // the private set accessor, used inside the class
    }

    public void Print() => Console.WriteLine($"{number} ({status}), note: {note}");
}
