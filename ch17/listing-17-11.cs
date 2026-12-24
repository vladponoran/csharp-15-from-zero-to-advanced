// Listing 17.11: Where an override calls base: first, after its own checks, or around it
Item[] items = [new Dvd("Arrival"), new ReferenceBook("Atlas"), new AuditedItem("Old map")];
foreach (Item item in items)
{
    Console.WriteLine($"{item.GetType().Name}:");
    try
    {
        item.Checkout("Ana");
        item.Checkout("Dan");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"  refused: {e.Message}");
    }
}

class Item(string title)
{
    public string Title { get; } = title;
    public string? Borrower { get; private set; }

    // The contract: Checkout refuses an item that is already lent, otherwise records the borrower
    public virtual void Checkout(string member)
    {
        if (Borrower is not null)
        {
            throw new InvalidOperationException($"{Title} is already lent to {Borrower}.");
        }
        Borrower = member;
        Console.WriteLine($"  Item.Checkout: {Title} lent to {member}");
    }
}

class Dvd(string title) : Item(title)
{
    // base first: the extra work happens only if the base class accepted the checkout
    public override void Checkout(string member)
    {
        base.Checkout(member);
        Console.WriteLine($"  Dvd.Checkout: deposit of 5.00 charged to {member}");
    }
}

class ReferenceBook(string title) : Item(title)
{
    // own check first: a reference book is never lent, so base is not called at all
    public override void Checkout(string member) =>
        throw new InvalidOperationException($"{Title} is for reading in the library only.");
}

class AuditedItem(string title) : Item(title)
{
    // around: code before and after the base call, and a record of the failure
    public override void Checkout(string member)
    {
        Console.WriteLine($"  audit: {member} asks for {Title}");
        try
        {
            base.Checkout(member);
            Console.WriteLine("  audit: done");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("  audit: refused");
            throw;
        }
    }
}
