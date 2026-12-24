namespace Shop;

public class Product
{
    public string Name = "";                        // everyone
    internal int stock;                             // this assembly
    protected decimal cost;                         // derived classes, in any assembly
    protected internal string sku = "";             // this assembly OR derived classes
    private protected int reorderLevel;             // derived classes AND this assembly

    public string Describe() => $"{Name} ({sku}): {stock} in stock, reorder at {reorderLevel}";
}

public class SeasonalProduct : Product              // derived, same assembly: everything except private
{
    public void Prepare()
    {
        stock = 40;
        cost = 3.20m;
        sku = "SEA-01";
        reorderLevel = 10;
    }
}

internal class Warehouse                            // not derived, same assembly
{
    public void Restock(Product product)
    {
        product.stock += 100;                       // internal: fine
        product.sku = "WH-" + product.Name;         // protected internal: fine through "internal"
    }
}
