#:property PublishAot=false
// Challenge 50: a container with scopes, lists and a check in advance
using System.Collections;
using System.Reflection;

var kitchen = new Kitchen();
kitchen.Add<Catalog, Catalog>(Life.Shared);
kitchen.Add<Basket, Basket>(Life.Scoped);
kitchen.Add<IRule, NotTooMany>(Life.Shared);
kitchen.Add<IRule, NotTooHeavy>(Life.Shared);
kitchen.Add<Checkout, Checkout>(Life.Always);
Console.WriteLine($"check: {string.Join("; ", kitchen.Check().DefaultIfEmpty("no problems"))}");

using (Scope main = kitchen.Open())
{
    foreach (string reader in (string[])["Ana", "Ion"])
    {
        using Scope visit = main.Open();
        Checkout one = visit.Get<Checkout>(), two = visit.Get<Checkout>();
        Console.WriteLine($"{reader}: two checkouts {one != two}, one basket {one.Basket == two.Basket}, basket {one.Basket.Number}, {one.Rules} rules");
    }
    Console.WriteLine($"the same catalog as in the visits: {main.Get<Catalog>() == Catalog.Last}");
}

var wrong = new Kitchen();
wrong.Add<Checkout, Checkout>(Life.Shared);
wrong.Add<Basket, Basket>(Life.Scoped);
wrong.Add<Chicken, Chicken>(Life.Always);
wrong.Add<Egg, Egg>(Life.Always);
foreach (string problem in wrong.Check())
{
    Console.WriteLine($"check: {problem}");
}

public enum Life { Shared, Scoped, Always }

public sealed class Kitchen
{
    internal readonly record struct Recipe(Type Implementation, Life Life);

    private readonly Dictionary<Type, List<Recipe>> recipes = [];

    public void Add<TService, TImplementation>(Life life) where TImplementation : class, TService
    {
        if (!recipes.TryGetValue(typeof(TService), out List<Recipe>? list))
        {
            recipes.Add(typeof(TService), list = []);
        }
        list.Add(new Recipe(typeof(TImplementation), life));
    }

    public Scope Open() => new(this, null);

    internal IReadOnlyList<Recipe> For(Type service) => recipes.TryGetValue(service, out List<Recipe>? list) ? list : [];

    internal static Type? ElementOf(Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>) ? type.GetGenericArguments()[0] : null;

    internal static IEnumerable<Type> Needs(Type implementation) =>
        implementation.GetConstructors().Single().GetParameters().Select(parameter => parameter.ParameterType);

    // Goes through all the recipes without creating a single object
    public IEnumerable<string> Check() =>
        recipes.SelectMany(entry => entry.Value.SelectMany(recipe => Check(entry.Key, recipe, [], null))).Distinct();

    private IEnumerable<string> Check(Type service, Recipe recipe, Type[] path, Type? keeper)
    {
        if (path.Contains(service))
        {
            return [$"a circle: {string.Join(" -> ", [.. path.Select(t => t.Name), service.Name])}"];
        }
        if (keeper is not null && recipe.Life == Life.Scoped)
        {
            IEnumerable<Type> way = [.. path.SkipWhile(t => t != keeper), service];
            return [$"{keeper.Name} would keep the scoped {service.Name} for ever: {string.Join(" -> ", way.Select(t => t.Name))}"];
        }
        Type? next = recipe.Life == Life.Shared ? service : keeper;             // the nearest shared object above
        return Needs(recipe.Implementation).SelectMany(need =>
        {
            Type wanted = ElementOf(need) ?? need;
            IReadOnlyList<Recipe> found = For(wanted);
            return found.Count == 0 && wanted == need
                ? [$"{service.Name} needs {need.Name}, and there is no recipe"]
                : (wanted == need ? found.TakeLast(1) : found).SelectMany(other => Check(wanted, other, [.. path, service], next));
        });
    }
}

// The objects of one scope. The outermost scope also keeps the shared ones.
public sealed class Scope : IDisposable
{
    private readonly Kitchen kitchen;
    private readonly Scope root;
    private readonly Dictionary<Kitchen.Recipe, object> kept = [];
    private readonly Stack<IDisposable> toClose = [];

    internal Scope(Kitchen kitchen, Scope? root) => (this.kitchen, this.root) = (kitchen, root ?? this);

    public Scope Open() => new(kitchen, root);

    public T Get<T>() where T : class => (T)Get(typeof(T));

    private object Get(Type service)
    {
        if (Kitchen.ElementOf(service) is Type element)
        {
            var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(element))!;
            foreach (Kitchen.Recipe recipe in kitchen.For(element))
            {
                list.Add(Make(recipe));
            }
            return list;
        }
        return kitchen.For(service) is [.., var last] ? Make(last) : throw new InvalidOperationException($"no recipe for {service.Name}");
    }

    private object Make(Kitchen.Recipe recipe)
    {
        Scope home = recipe.Life == Life.Shared ? root : this;                     // a shared object takes its parts from the outermost scope
        if (recipe.Life != Life.Always && home.kept.TryGetValue(recipe, out object? existing))
        {
            return existing;
        }
        object result = recipe.Implementation.GetConstructors().Single().Invoke([.. Kitchen.Needs(recipe.Implementation).Select(home.Get)]);
        if (recipe.Life != Life.Always)
        {
            home.kept.Add(recipe, result);
        }
        if (result is IDisposable disposable)
        {
            home.toClose.Push(disposable);
        }
        return result;
    }

    public void Dispose()
    {
        while (toClose.TryPop(out IDisposable? next))
        {
            next.Dispose();
        }
    }
}

public sealed class Catalog : IDisposable
{
    public Catalog() => Last = this;
    public static Catalog? Last { get; private set; }
    public void Dispose() => Console.WriteLine("catalog closed");
}
public sealed class Basket : IDisposable
{
    private static int count;
    public int Number { get; } = ++count;
    public void Dispose() => Console.WriteLine($"basket {Number} closed");
}
public interface IRule;
public sealed class NotTooMany : IRule;
public sealed class NotTooHeavy : IRule;
public sealed class Checkout(Catalog catalog, Basket basket, IEnumerable<IRule> rules)
{
    public Catalog Catalog => catalog;
    public Basket Basket => basket;
    public int Rules => rules.Count();
}
public sealed class Chicken(Egg egg)
{
    public Egg Egg => egg;
}
public sealed class Egg(Chicken chicken)
{
    public Chicken Chicken => chicken;
}
