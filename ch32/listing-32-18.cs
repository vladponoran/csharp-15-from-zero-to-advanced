// Listing 32.18: Distinct, Union, Intersect, Except and their By variants; Concat, Append, Prepend
string[] ana = ["Dune", "Emma", "Kim", "Emma", "Ulysses"];
string[] ion = ["Kim", "dune", "Beloved", "Kim"];

// Distinct removes repeated items and keeps the first occurrence, in the order of the source
Console.WriteLine($"Distinct:          {string.Join(", ", ana.Distinct())}");

// The set operators return new sequences without duplicates; the sources do not change
Console.WriteLine($"Union:             {string.Join(", ", ana.Union(ion))}");
Console.WriteLine($"Union, any case:   {string.Join(", ", ana.Union(ion, StringComparer.OrdinalIgnoreCase))}");
Console.WriteLine($"Intersect:         {string.Join(", ", ana.Intersect(ion))}");
Console.WriteLine($"Except:            {string.Join(", ", ana.Except(ion))}");
Console.WriteLine($"Except, any case:  {string.Join(", ", ana.Except(ion, StringComparer.OrdinalIgnoreCase))}");
Console.WriteLine($"ana is unchanged:  {string.Join(", ", ana)}");

// Concat keeps everything, duplicates included; Append and Prepend add one item
Console.WriteLine($"Concat:            {string.Join(", ", ana.Concat(ion))}");
Console.WriteLine($"Prepend, Append:   {string.Join(", ", ana.Take(2).Prepend("[").Append("]"))}");

// The By variants compare a key of each item
Book[] shelf = [new("Dune", 1965), new("Dune", 1984), new("Emma", 1815)];
Book[] wanted = [new("Emma", 2003), new("Kim", 1901)];
Console.WriteLine($"DistinctBy(title): {string.Join(", ", shelf.DistinctBy(b => b.Title))}");
Console.WriteLine($"ExceptBy(title):   {string.Join(", ", shelf.ExceptBy(wanted.Select(w => w.Title), b => b.Title))}");
Console.WriteLine($"IntersectBy:       {string.Join(", ", shelf.IntersectBy(wanted.Select(w => w.Title), b => b.Title))}");
Console.WriteLine($"UnionBy(title):    {string.Join(", ", shelf.UnionBy(wanted, b => b.Title))}");

// HashSet's methods change the set itself (section 26.3); LINQ's leave it alone
var mine = new HashSet<string>(ana);
IEnumerable<string> both = mine.Intersect(ion);
Console.WriteLine($"LINQ Intersect: {string.Join(", ", both)}; set still has {mine.Count}");
mine.IntersectWith(ion);
Console.WriteLine($"IntersectWith:  set now has {mine.Count}: {string.Join(", ", mine)}");

// DefaultIfEmpty: an empty sequence becomes a sequence of one default item
int[] none = [];
Console.WriteLine($"DefaultIfEmpty: [{string.Join(", ", none.DefaultIfEmpty())}], with a value: [{string.Join(", ", none.DefaultIfEmpty(-1))}]");

record Book(string Title, int Year)
{
    public override string ToString() => $"{Title} {Year}";
}
