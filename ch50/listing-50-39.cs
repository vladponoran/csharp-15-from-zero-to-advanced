#:project Inversion/Orders
#:project Inversion/Invoices
#:property PublishAot=false
// Listing 50.39: the program connects two projects of which only one knows the other
using System.Reflection;
using Invoices;
using Orders;

var desk = new OrderDesk(new InvoicePrinter(Console.Out));
desk.Accept("Dune", 9.5m);
desk.Accept("Emma", 7m);

Console.WriteLine($"Invoices knows Orders: {Knows(typeof(InvoicePrinter), typeof(OrderDesk))}");
Console.WriteLine($"Orders knows Invoices: {Knows(typeof(OrderDesk), typeof(InvoicePrinter))}");

static bool Knows(Type one, Type other) =>
    one.Assembly.GetReferencedAssemblies().Any(name => name.Name == other.Assembly.GetName().Name);
