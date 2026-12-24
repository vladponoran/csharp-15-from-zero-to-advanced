// Exercise 13.2 (solution): from parallel arrays to an array of objects
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] names = ["pen", "notebook", "backpack", "ruler"];
decimal[] prices = [2.50m, 7.90m, 89.00m, 3.20m];
int[] quantities = [10, 4, 1, 5];

Product[] products = new Product[names.Length];
for (int i = 0; i < products.Length; i++)
{
    products[i] = new Product(names[i], prices[i], quantities[i]);
}

decimal total = 0;
Product mostExpensive = products[0];
foreach (Product p in products)
{
    Console.WriteLine(p.Describe());
    total += p.Total();
    if (p.Price > mostExpensive.Price)
    {
        mostExpensive = p;
    }
}
Console.WriteLine($"total: {total:F2}");
Console.WriteLine($"most expensive: {mostExpensive.Name}");

products[1].ChangeQuantity(-4);
Console.WriteLine($"after selling all notebooks: {products[1].Describe()}");

class Product
{
    public readonly string Name;
    public readonly decimal Price;
    private int quantity;

    public Product(string name, decimal price, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        Name = name;
        Price = price;
        this.quantity = quantity;
    }

    public decimal Total() => Price * quantity;

    public void ChangeQuantity(int delta)
    {
        if (quantity + delta < 0)
        {
            throw new InvalidOperationException($"Only {quantity} {Name}(s) in stock.");
        }
        quantity += delta;
    }

    public string Describe() => $"{Name,-10} {quantity,3} x {Price,6:F2} = {Total(),7:F2}";
}
