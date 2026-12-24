// ShelfExtensions.cs: indexers, ^ and += for the vendor's Shelf
using Vendor.Catalog;

namespace Desk.Extensions;

public static class ShelfExtensions
{
    extension(Shelf shelf)
    {
        // Count and this[int] together make shelf[^1] work
        public int Count => shelf.Capacity;

        public Item? this[int slot]
        {
            get => shelf.GetAt(slot);
            set => shelf.PutAt(slot, value);
        }

        // Lookup by ISBN: a second indexer, with a string parameter
        public Item? this[string isbn]
        {
            get
            {
                for (int slot = 0; slot < shelf.Capacity; slot++)
                {
                    if (shelf.GetAt(slot) is Item item && item.Isbn == isbn) return item;
                }
                return null;
            }
        }

        public bool IsFull => shelf.Used == shelf.Capacity;

        public decimal TotalValue
        {
            get
            {
                decimal total = 0;
                for (int slot = 0; slot < shelf.Capacity; slot++)
                {
                    total += shelf.GetAt(slot)?.Price ?? 0;
                }
                return total;
            }
        }

        // shelf += item puts the item into the first free slot
        public void operator +=(Item item)
        {
            for (int slot = 0; slot < shelf.Capacity; slot++)
            {
                if (shelf.GetAt(slot) is null)
                {
                    shelf.PutAt(slot, item);
                    return;
                }
            }
            throw new InvalidOperationException($"shelf {shelf.Label} is full");
        }
    }
}
