using System.Diagnostics.CodeAnalysis;

Console.WriteLine("The shop is open.");
if (Features.OnlineOrders)
{
    using var orders = new OnlineOrders();
    Console.WriteLine(orders.Describe());
}

public static class Features
{
    [FeatureSwitchDefinition("Shop.OnlineOrders")]
    public static bool OnlineOrders => !AppContext.TryGetSwitch("Shop.OnlineOrders", out bool enabled) || enabled;
}

// The only class that needs the network, and with it a large part of .NET
public sealed class OnlineOrders : IDisposable
{
    private readonly HttpClient client = new() { BaseAddress = new Uri("https://shop.example/orders/") };

    public string Describe() => $"Orders come from {client.BaseAddress}";

    public void Dispose() => client.Dispose();
}
