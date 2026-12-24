// Listing 30.23: a pure core that folds events into state, and a thin shell around it
using System.Collections.Immutable;

CartEvent[] history =
[
    new Added("Dune", 1),
    new Added("Emma", 2),
    new Added("Dune", 1),
    new Removed("Emma"),
    new Added("Walden", 1),
    new Cleared(),
    new Added("Persuasion", 3),
];

// The shell: it prints; the core only computes
Cart current = Cart.Empty;
foreach (CartEvent e in history)
{
    current = Cart.Apply(current, e);
    Console.WriteLine($"{Describe(e),-22}-> {current}");
}

// Because Apply is pure, any past state can be rebuilt from the events
Cart afterThree = Replay(history, 3);
Console.WriteLine($"after the first 3 events: {afterThree}");
Console.WriteLine($"replaying everything gives an equal total: {Replay(history, history.Length).Count == current.Count}");

static Cart Replay(CartEvent[] events, int count)
{
    Cart cart = Cart.Empty;
    for (int i = 0; i < count; i++)
    {
        cart = Cart.Apply(cart, events[i]);
    }
    return cart;
}

static string Describe(CartEvent e) => e switch
{
    Added a => $"add {a.Quantity} x {a.Title}",
    Removed r => $"remove {r.Title}",
    Cleared => "clear",
};

record Added(string Title, int Quantity);
record Removed(string Title);
record Cleared;

union CartEvent(Added, Removed, Cleared);

sealed record Cart(ImmutableSortedDictionary<string, int> Items)
{
    public static readonly Cart Empty = new(ImmutableSortedDictionary<string, int>.Empty);

    public int Count
    {
        get
        {
            int total = 0;
            foreach (var (_, quantity) in Items)
            {
                total += quantity;
            }
            return total;
        }
    }

    // The whole logic: old state + event -> new state. No printing, no clock, no mutation.
    public static Cart Apply(Cart cart, CartEvent e) => e switch
    {
        Added a => new(cart.Items.SetItem(a.Title, cart.Items.GetValueOrDefault(a.Title) + a.Quantity)),
        Removed r => new(cart.Items.Remove(r.Title)),
        Cleared => Empty,
    };

    public override string ToString() =>
        Items.IsEmpty ? "(empty)" : $"{string.Join(", ", Items)}, {Count} items";
}
