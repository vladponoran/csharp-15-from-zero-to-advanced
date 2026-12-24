// Listing 15.25: aliases, using static on your own classes, and the namespace alias qualifier ::
using Shop.Catalog;
using ShippingItem = Shop.Shipping.Item;            // an alias for one type
using Ship = Shop.Shipping;                         // an alias for a namespace
using Grid = int[,];                                // C# 12: an alias for any type
using static Shop.Tools.Units;                      // the static members of one class
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Item book = new Item("book");                       // Shop.Catalog.Item, through using
ShippingItem parcel = new ShippingItem(2.5);        // Shop.Shipping.Item, through the alias
Ship::Item box = new Ship::Item(0.4);               // :: looks only for an alias
Console.WriteLine($"{book.Name}, parcels of {parcel.Kilograms} kg and {box.Kilograms} kg");

Grid board = new int[2, 3];
board[1, 2] = 7;
Console.WriteLine($"board: {board.GetLength(0)} x {board.GetLength(1)}, board[1, 2] = {board[1, 2]}");

Console.WriteLine($"2.5 kg = {ToPounds(2.5):F2} lb, max weight {MaxKilograms} kg");   // no class name
global::System.Console.WriteLine("global:: starts the lookup at the global namespace");

namespace Shop.Catalog
{
    class Item(string name)
    {
        public string Name { get; } = name;
    }
}

namespace Shop.Shipping
{
    class Item(double kilograms)
    {
        public double Kilograms { get; } = kilograms;
    }
}

namespace Shop.Tools
{
    static class Units
    {
        public const double MaxKilograms = 30;

        public static double ToPounds(double kilograms) => kilograms * 2.20462;
    }
}
