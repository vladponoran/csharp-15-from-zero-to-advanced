#:package Microsoft.Extensions.DependencyInjection@11.0.1
// Listing 50.17: the container of .NET and its three lifetimes
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<Catalog>();
services.AddScoped<Basket>();
services.AddTransient<Receipt>();
services.AddScoped<Checkout>();

using (ServiceProvider provider = services.BuildServiceProvider(validateScopes: true))
{
    foreach (string reader in (string[])["Ana", "Ion"])
    {
        Console.WriteLine($"{reader} comes in");
        using IServiceScope visit = provider.CreateScope();
        Console.WriteLine("  first question:  " + visit.ServiceProvider.GetRequiredService<Checkout>());
        Console.WriteLine("  second question: " + visit.ServiceProvider.GetRequiredService<Checkout>());
        Console.WriteLine("  a receipt:       " + visit.ServiceProvider.GetRequiredService<Receipt>().Name);
    }
    Console.WriteLine("the library closes");
}

// Gives each object a name: Basket 1, Basket 2, ...
public abstract class Named : IDisposable
{
    private static readonly Dictionary<string, int> numbers = [];

    protected Named()
    {
        string type = GetType().Name;
        numbers[type] = numbers.GetValueOrDefault(type) + 1;
        Name = $"{type} {numbers[type]}";
    }

    public string Name { get; }
    public void Dispose() => Console.WriteLine($"  {Name} closed");
}

public sealed class Catalog : Named;
public sealed class Basket : Named;
public sealed class Receipt : Named;
public sealed class Checkout(Catalog catalog, Basket basket, Receipt receipt) : Named
{
    public override string ToString() => $"{Name} with {catalog.Name}, {basket.Name}, {receipt.Name}";
}
