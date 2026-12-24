#:package Microsoft.Extensions.DependencyInjection@11.0.1
// Exercise 50.2: the recipes are right
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddScoped<Kiosk>();                                                       // uses the customer of the visit
services.AddSingleton<Till>();                                                     // remembers the money of all visits
services.AddScoped<Customer>();
services.AddSingleton<IPrinter, PaperPrinter>();                                   // a single recipe

using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
for (int day = 1; day <= 2; day++)
{
    using IServiceScope visit = provider.CreateScope();
    var kiosk = visit.ServiceProvider.GetRequiredService<Kiosk>();
    kiosk.Sell("newspaper", 2m);
    kiosk.Sell("map", 5m);
    Console.WriteLine($"visit {day}: {kiosk.Customer.Bought} things bought, {visit.ServiceProvider.GetRequiredService<Till>().Total} in the till");
}

public sealed class Kiosk(Customer customer, Till till, IPrinter printer)
{
    public Customer Customer => customer;

    public void Sell(string thing, decimal price)
    {
        customer.Bought++;
        till.Total += price;
        printer.Print($"{thing}: {price}");
    }
}

public sealed class Customer { public int Bought { get; set; } }                   // one for each visit
public sealed class Till { public decimal Total { get; set; } }                    // one for the whole kiosk
public interface IPrinter { void Print(string text); }
public sealed class PaperPrinter : IPrinter { public void Print(string text) => Console.WriteLine($"  receipt: {text}"); }
