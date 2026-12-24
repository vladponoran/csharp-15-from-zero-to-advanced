// Listing 18.9: explicit implementation of two interface members with the same name
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Camera camera = new Camera("Nikon Z6", 1450m, 35m);
ISellable forSale = camera;
IRentable forRent = camera;

Console.WriteLine($"{camera.Model}: sale price {forSale.Price:F2}, rent per day {forRent.Price:F2}");
Console.WriteLine(camera.Quote(3));
// Console.WriteLine(camera.Price);             // error CS1061: Camera has no member called Price
Console.WriteLine(((IRentable)camera).Price);   // a cast is enough to reach it

interface ISellable
{
    decimal Price { get; }                      // the price of buying the item
}

interface IRentable
{
    decimal Price { get; }                      // the price of one day of rent
}

class Camera(string model, decimal salePrice, decimal dailyRent) : ISellable, IRentable
{
    public string Model { get; } = model;

    decimal ISellable.Price => salePrice;       // explicit: no access modifier, the interface's name first
    decimal IRentable.Price => dailyRent;

    public string Quote(int days)
    {
        IRentable rentable = this;              // inside the class, too, only through the interface
        decimal rent = rentable.Price * days;
        decimal sale = ((ISellable)this).Price;
        return $"renting for {days} days costs {rent:F2}, {rent / sale:P1} of the sale price";
    }
}
