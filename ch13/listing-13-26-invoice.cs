// Listing 13.26, second file: the rest of the Invoice class
using System.Globalization;

partial class Invoice
{
    public partial Invoice(int number, string customer)
    {
        this.number = number;
        this.customer = customer;
    }

    public string Render()
    {
        CultureInfo invariant = CultureInfo.InvariantCulture;
        decimal total = 0;
        string text = $"Invoice {number} for {customer}";
        for (int i = 0; i < count; i++)
        {
            text += Environment.NewLine + string.Format(invariant, "  {0,-16}{1,10:F2}", descriptions[i], amounts[i]);
            total += amounts[i];
        }
        return text + Environment.NewLine + string.Format(invariant, "  {0,-16}{1,10:F2}", "total", total);
    }
}
