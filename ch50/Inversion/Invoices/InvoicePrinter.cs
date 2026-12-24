using System.Globalization;
using Orders;

namespace Invoices;

public sealed class InvoicePrinter(TextWriter output) : IOrderListener
{
    public void Accepted(Order order) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Invoice for order {order.Number}: {order.Title}, {order.Price:0.00}"));
}
