#:package Microsoft.Extensions.DependencyInjection@11.0.1
// Listing 50.19: several recipes for one type, keys, generic recipes and wrappers
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var services = new ServiceCollection();

// 1. The same interface several times
services.AddSingleton<IRule, NotTooHeavy>();
services.AddSingleton<IRule, HasReceiver>();
services.AddSingleton<Counter>();

// 2. The same type under different names
services.AddKeyedSingleton<IPrices>("letters", new FixedPrice(2.00m));
services.AddKeyedSingleton<IPrices>("parcels", new FixedPrice(9.00m));
services.AddSingleton<Quote>();

// 3. One recipe for all the types T
services.AddSingleton(typeof(IStore<>), typeof(MemoryStore<>));

// 4. A recipe as a function: here, a wrapper around another object
services.AddSingleton<SlowTitles>();
services.AddSingleton<ITitles>(provider => new CachedTitles(provider.GetRequiredService<SlowTitles>()));

// 5. Only if nobody has said something else before
services.TryAddSingleton<IPrices>(new FixedPrice(1.00m));
services.TryAddSingleton<IPrices>(new FixedPrice(5.00m));

using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
Console.WriteLine($"1. all the rules: {provider.GetRequiredService<Counter>().Rules}");
Console.WriteLine($"   a single one:  {provider.GetRequiredService<IRule>().GetType().Name}");
Console.WriteLine($"2. {provider.GetRequiredService<Quote>()}");
IStore<string> names = provider.GetRequiredService<IStore<string>>();
IStore<Version> versions = provider.GetRequiredService<IStore<Version>>();
Console.WriteLine($"3. {names.Describe()}, {versions.Describe()}");
Console.WriteLine($"4. {provider.GetRequiredService<ITitles>().GetType().Name}");
Console.WriteLine($"5. {provider.GetRequiredService<IPrices>().Price:0.00}");
Console.WriteLine($"   unknown: {provider.GetService<Uri>()?.ToString() ?? "null"}, and all of an unknown kind: {provider.GetServices<Uri>().Count()}");

public interface IRule;
public sealed class NotTooHeavy : IRule;
public sealed class HasReceiver : IRule;
public sealed class Counter(IEnumerable<IRule> rules)
{
    public string Rules => string.Join(", ", rules.Select(rule => rule.GetType().Name));
}

public interface IPrices { decimal Price { get; } }
public sealed record FixedPrice(decimal Price) : IPrices;
public sealed class Quote([FromKeyedServices("letters")] IPrices letters, [FromKeyedServices("parcels")] IPrices parcels)
{
    public override string ToString() => FormattableString.Invariant($"letter {letters.Price}, parcel {parcels.Price}");
}

public interface IStore<T> { string Describe(); }
public sealed class MemoryStore<T> : IStore<T>
{
    public string Describe() => $"a store for {typeof(T).Name}";
}

public interface ITitles;
public sealed class SlowTitles : ITitles;
public sealed class CachedTitles(ITitles inner) : ITitles
{
    public ITitles Inner => inner;
}
