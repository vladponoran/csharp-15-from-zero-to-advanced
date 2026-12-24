// Listing 13.26: one class in two files, with #:include and a partial constructor
#:include listing-13-26-invoice.cs

Invoice invoice = new Invoice(2026, "Ana");
invoice.AddLine("consulting", 3, 400m);
invoice.AddLine("travel", 1, 150m);
Console.WriteLine(invoice.Render());

// This part: the data and the operations that change them
partial class Invoice
{
    private readonly int number;
    private readonly string customer;
    private string[] descriptions = new string[4];
    private decimal[] amounts = new decimal[4];
    private int count;

    public partial Invoice(int number, string customer);    // declared here, implemented in the other file

    public void AddLine(string description, int quantity, decimal price)
    {
        descriptions[count] = $"{quantity} x {description}";
        amounts[count] = quantity * price;
        count++;
    }
}
