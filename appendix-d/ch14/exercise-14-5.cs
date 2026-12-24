// Exercise 14.5: a shopping cart with computed properties
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Cart cart = new Cart();
cart.Add(new CartLine { Product = "pen", UnitPrice = 2.50m, Quantity = 4 });
cart.Add(new CartLine { Product = "backpack", UnitPrice = 89.00m, Quantity = 1, DiscountPercent = 20 });
cart.Add(new CartLine { Product = "notebook", UnitPrice = 7.90m, Quantity = 3, DiscountPercent = 10 });
cart.Print();

try
{
    cart.Add(new CartLine { Product = "ruler", UnitPrice = 3.20m, Quantity = 1, DiscountPercent = 75 });
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused: discount {e.ActualValue}%");
}

class CartLine
{
    public required string Product { get; init; }

    public decimal UnitPrice
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }

    public int Quantity
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    } = 1;

    public int DiscountPercent
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 50);
            field = value;
        }
    }

    public decimal Subtotal => UnitPrice * Quantity;
    public decimal Discount => Math.Round(Subtotal * DiscountPercent / 100m, 2);
    public decimal Total => Subtotal - Discount;
}

class Cart
{
    private CartLine[] lines = new CartLine[2];

    public int LineCount { get; private set; }
    public bool IsEmpty => LineCount == 0;

    public int ItemCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < LineCount; i++)
            {
                count += lines[i].Quantity;
            }
            return count;
        }
    }

    public decimal GrandTotal
    {
        get
        {
            decimal total = 0;
            for (int i = 0; i < LineCount; i++)
            {
                total += lines[i].Total;
            }
            return total;
        }
    }

    public void Add(CartLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (LineCount == lines.Length)
        {
            Array.Resize(ref lines, lines.Length * 2);
        }
        lines[LineCount] = line;
        LineCount++;
    }

    public void Print()
    {
        for (int i = 0; i < LineCount; i++)
        {
            CartLine l = lines[i];
            Console.WriteLine($"{l.Product,-10}{l.Quantity,3} x {l.UnitPrice,6:F2} = {l.Subtotal,7:F2}" +
                $"  -{l.Discount,6:F2}  {l.Total,7:F2}");
        }
        Console.WriteLine($"{ItemCount} items in {LineCount} lines, total {GrandTotal:F2}");
    }
}
