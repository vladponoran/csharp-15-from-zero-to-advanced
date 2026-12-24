// Listing 14.16: reporting changes from setters, with field and [CallerMemberName]
using System.Runtime.CompilerServices;

Invoice invoice = new Invoice();
invoice.Customer = "Ana";
invoice.Quantity = 3;
invoice.Quantity = 3;                               // the same value: nothing to report
invoice.Customer = "Ana Pop";
Console.WriteLine($"{invoice.ChangeCount} changes, last: {invoice.LastChanged}");

class Invoice
{
    public string Customer
    {
        get;
        set
        {
            if (value != field)
            {
                field = value;
                OnChanged();                        // the compiler passes "Customer"
            }
        }
    } = "";

    public int Quantity
    {
        get;
        set
        {
            if (value != field)
            {
                field = value;
                OnChanged();                        // the compiler passes "Quantity"
            }
        }
    }

    public int ChangeCount { get; private set; }
    public string LastChanged { get; private set; } = "(nothing)";

    private void OnChanged([CallerMemberName] string property = "")
    {
        ChangeCount++;
        LastChanged = property;
        Console.WriteLine($"  {property} changed");
    }
}
