// Exercise 30.1: an inventory with a cancelable "changing" event, a "changed" event and a threshold event
using System.ComponentModel;

var stock = new AuditedInventory("Dune", quantity: 5, lowLevel: 2);
stock.QuantityChanging += (sender, e) =>
{
    if (e.NewQuantity < 0)
    {
        e.Cancel = true;
        e.Reason = $"only {e.OldQuantity} in stock";
    }
};
stock.QuantityChanged += (sender, e) => Console.WriteLine($"  changed: {e.OldQuantity} -> {e.NewQuantity}");
stock.LowStock += (sender, e) => Console.WriteLine($"  low stock: order more {((Inventory)sender!).Item}");

int[] moves = [-2, -2, -3, +4, 0, -4];
foreach (int change in moves)
{
    Console.WriteLine($"change {change:+0;-0;0}: {stock.Change(change)}");
}
Console.WriteLine($"audit: {string.Join(" | ", stock.Audit)}");

public class QuantityChangingEventArgs(int oldQuantity, int newQuantity) : CancelEventArgs
{
    public int OldQuantity { get; } = oldQuantity;
    public int NewQuantity { get; } = newQuantity;
    public string? Reason { get; set; }
}

public class QuantityChangedEventArgs(int oldQuantity, int newQuantity) : EventArgs
{
    public int OldQuantity { get; } = oldQuantity;
    public int NewQuantity { get; } = newQuantity;
}

public class Inventory(string item, int quantity, int lowLevel)
{
    public string Item { get; } = item;
    public int Quantity { get; private set; } = quantity;

    public event EventHandler<QuantityChangingEventArgs>? QuantityChanging;
    public event EventHandler<QuantityChangedEventArgs>? QuantityChanged;
    public event EventHandler? LowStock;

    public string Change(int delta)
    {
        if (delta == 0)
        {
            return "nothing to do";
        }
        var changing = new QuantityChangingEventArgs(Quantity, Quantity + delta);
        OnQuantityChanging(changing);
        if (changing.Cancel)
        {
            return $"refused ({changing.Reason ?? "no reason given"})";
        }
        int old = Quantity;
        Quantity += delta;
        OnQuantityChanged(new QuantityChangedEventArgs(old, Quantity));
        if (old > lowLevel && Quantity <= lowLevel)                 // only when the level is crossed
        {
            OnLowStock(EventArgs.Empty);
        }
        return $"now {Quantity}";
    }

    protected virtual void OnQuantityChanging(QuantityChangingEventArgs e) => QuantityChanging?.Invoke(this, e);
    protected virtual void OnQuantityChanged(QuantityChangedEventArgs e) => QuantityChanged?.Invoke(this, e);
    protected virtual void OnLowStock(EventArgs e) => LowStock?.Invoke(this, e);
}

public sealed class AuditedInventory(string item, int quantity, int lowLevel) : Inventory(item, quantity, lowLevel)
{
    private readonly List<string> audit = [];

    public IReadOnlyList<string> Audit => audit;

    protected override void OnQuantityChanged(QuantityChangedEventArgs e)
    {
        audit.Add($"{e.OldQuantity}->{e.NewQuantity}");             // the derived class reacts first
        base.OnQuantityChanged(e);                                  // then the listeners are told
    }
}
