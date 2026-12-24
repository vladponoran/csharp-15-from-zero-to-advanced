#:property PublishAot=false
// Listing 50.16: a container in seventy lines
using System.Reflection;

using (var kitchen = new Kitchen())
{
    kitchen.Add<IClock, WallClock>(shared: true);
    kitchen.Add<Mailer, Mailer>(shared: true);
    kitchen.Add<Letter, Letter>(shared: false);
    kitchen.Add<Office, Office>(shared: false);

    Office first = kitchen.Get<Office>(), second = kitchen.Get<Office>();
    Console.WriteLine($"the same office: {ReferenceEquals(first, second)}, the same mailer: {ReferenceEquals(first.Mailer, second.Mailer)}");
}

using var broken = new Kitchen();
broken.Add<Chicken, Chicken>(shared: false);
broken.Add<Egg, Egg>(shared: false);
foreach (Func<object> order in (Func<object>[])[broken.Get<Office>, broken.Get<Chicken>])
{
    try
    {
        order();
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine(e.Message);
    }
}

public sealed class Kitchen : IDisposable
{
    private readonly Dictionary<Type, (Type Implementation, bool Shared)> recipes = [];
    private readonly Dictionary<Type, object> shared = [];
    private readonly Stack<IDisposable> toClose = [];              // the last one that was created is closed first
    private readonly List<Type> inWork = [];                       // what is being prepared at the moment

    public void Add<TService, TImplementation>(bool shared) where TImplementation : class, TService =>
        recipes[typeof(TService)] = (typeof(TImplementation), shared);

    public T Get<T>() where T : class => (T)Get(typeof(T));

    private object Get(Type service)
    {
        if (shared.TryGetValue(service, out object? existing))
        {
            return existing;
        }
        if (!recipes.TryGetValue(service, out var recipe))
        {
            throw new InvalidOperationException($"no recipe for {string.Join(" -> ", [.. inWork.Select(t => t.Name), service.Name])}");
        }
        if (inWork.Contains(service))
        {
            throw new InvalidOperationException($"a circle: {string.Join(" -> ", [.. inWork.Select(t => t.Name), service.Name])}");
        }
        inWork.Add(service);
        try
        {
            // The heart of every container: look at the parameters of the constructor, and prepare each of them in the same way
            ConstructorInfo constructor = recipe.Implementation.GetConstructors().Single();
            object[] arguments = [.. constructor.GetParameters().Select(parameter => Get(parameter.ParameterType))];
            object result = constructor.Invoke(arguments);
            Console.WriteLine($"{recipe.Implementation.Name}({string.Join(", ", arguments.Select(a => a.GetType().Name))})");
            if (recipe.Shared)
            {
                shared.Add(service, result);
            }
            if (result is IDisposable disposable)
            {
                toClose.Push(disposable);
            }
            return result;
        }
        finally
        {
            inWork.RemoveAt(inWork.Count - 1);
        }
    }

    public void Dispose()
    {
        while (toClose.TryPop(out IDisposable? next))
        {
            next.Dispose();
        }
    }
}

public interface IClock;
public sealed class WallClock : IClock;
public sealed class Mailer(IClock clock) : IDisposable
{
    public IClock Clock => clock;
    public void Dispose() => Console.WriteLine("mailer closed");
}
public sealed class Letter(IClock clock)
{
    public IClock Clock => clock;
}
public sealed class Office(Mailer mailer, Letter letter)
{
    public Mailer Mailer => mailer;
    public Letter Letter => letter;
}
public sealed class Chicken(Egg egg)
{
    public Egg Egg => egg;
}
public sealed class Egg(Chicken chicken)
{
    public Chicken Chicken => chicken;
}
