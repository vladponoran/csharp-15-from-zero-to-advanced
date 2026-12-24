// Listing 15.24: name conflicts between namespaces, and what the compiler refuses
using Shop.Catalog;
using Shop.Shipping;

Item item = new();                                  // CS0104: Shop.Catalog.Item or Shop.Shipping.Item?
Shop.Catalog.Item book = new Shop.Catalog.Item();   // fine: the full name
Shop.Pricing price = new();                         // CS0118: Shop.Pricing is a namespace
Shop.Catalog.Order order = new();                   // CS0234: no Order in Shop.Catalog
Basket basket = new();                              // CS0246: no Basket anywhere

namespace Shop.Catalog
{
    class Item;
}

namespace Shop.Shipping
{
    class Item;
}

namespace Shop.Pricing
{
    class Discount;
}
