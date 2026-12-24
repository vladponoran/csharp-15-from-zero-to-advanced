// Listing 15.23: nested namespaces and how the compiler looks up a name
using Shop.Billing;

Invoice invoice = Invoice.Create("pen", 3);
Console.WriteLine(invoice.Describe());
Console.WriteLine(typeof(Invoice).FullName);
Console.WriteLine(typeof(Shop.Product).FullName);
Console.WriteLine(typeof(Shop.Billing.Formatting.Label).FullName);
Console.WriteLine(Shop.Billing.Formatting.Label.Make("total"));
Console.WriteLine(typeof(global::Label).FullName);

class Label                                         // in the global namespace
{
}

namespace Shop
{
    class Product(string name)
    {
        public string Name { get; } = name;
    }

    namespace Billing                               // the full name is Shop.Billing
    {
        using System.Globalization;                 // a using directive for this block only

        class Invoice
        {
            private readonly Product product;       // Shop.Product: found in an enclosing namespace
            private readonly int quantity;

            private Invoice(Product product, int quantity)
            {
                this.product = product;
                this.quantity = quantity;
            }

            public static Invoice Create(string name, int quantity) =>
                new Invoice(new Product(name), quantity);

            public string Describe() =>
                $"{quantity.ToString(CultureInfo.InvariantCulture)} x {product.Name}, " +
                $"label: {Formatting.Label.Make(product.Name)}";   // a namespace name relative to Shop.Billing
        }
    }
}

namespace Shop.Billing.Formatting                   // the same as three nested blocks
{
    class Label                                     // hides global::Label inside this namespace
    {
        public static string Make(string text) => $"[{text.ToUpperInvariant()}]";
    }
}
