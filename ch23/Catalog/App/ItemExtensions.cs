// ItemExtensions.cs: what our application adds to the vendor's Item and Format
using System.Globalization;
using Vendor.Catalog;

namespace Desk.Extensions;

public static class ItemExtensions
{
    extension(Item item)
    {
        public string Citation => $"{item.Author} ({item.Year}). {item.Title}.";

        public bool IsDigital => item.Format.IsDigital;

        public int AgeIn(int year) => year - item.Year;

        public void Deconstruct(out string title, out string author, out int year)
        {
            title = item.Title;
            author = item.Author;
            year = item.Year;
        }
    }

    // A static extension: a factory that the vendor did not provide
    extension(Item)
    {
        // "isbn;title;author;year;format;price"
        public static Item Parse(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 6)
            {
                throw new FormatException($"expected 6 fields, found {parts.Length}: '{line}'");
            }
            return new Item(parts[0], parts[1], parts[2],
                int.Parse(parts[3], CultureInfo.InvariantCulture),
                Enum.Parse<Format>(parts[4]),
                decimal.Parse(parts[5], CultureInfo.InvariantCulture));
        }
    }

    extension(Format format)
    {
        public bool IsDigital => format is Format.Ebook or Format.Audiobook;
    }
}
