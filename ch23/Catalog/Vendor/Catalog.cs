// Catalog.cs: a small catalog library, as its vendor ships it; we cannot change it
namespace Vendor.Catalog;

public enum Format { Hardcover, Paperback, Ebook, Audiobook }

public sealed class Item
{
    public Item(string isbn, string title, string author, int year, Format format, decimal price)
    {
        Isbn = isbn;
        Title = title;
        Author = author;
        Year = year;
        Format = format;
        Price = price;
    }

    public string Isbn { get; }
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
    public Format Format { get; }
    public decimal Price { get; }
}

public sealed class Shelf
{
    private readonly Item?[] slots;

    public Shelf(string label, int capacity)
    {
        Label = label;
        slots = new Item?[capacity];
    }

    public string Label { get; }
    public int Capacity => slots.Length;
    public int Used { get; private set; }

    public Item? GetAt(int slot) => slots[slot];

    public void PutAt(int slot, Item? item)
    {
        if (slots[slot] is not null) Used--;
        if (item is not null) Used++;
        slots[slot] = item;
    }
}
