// Listing 27.9: builders collect changes cheaply and produce one immutable result
using System.Collections.Immutable;

ImmutableList<int>.Builder years = ImmutableList.CreateBuilder<int>();
for (int year = 1810; year < 1820; year++)
{
    years.Add(year);                                 // changes the builder in place
}
ImmutableList<int> decade = years.ToImmutable();     // a snapshot; the builder stays usable
years.Add(1820);
Console.WriteLine($"decade: {decade.Count} years, builder: {years.Count}");

ImmutableList<int>.Builder edit = decade.ToBuilder(); // start from an existing immutable list
edit.RemoveAt(0);
edit.Insert(0, 1800);
Console.WriteLine($"edited: {edit.ToImmutable()[0]}..{edit[^1]}, original still starts with {decade[0]}");

ImmutableArray<string>.Builder exact = ImmutableArray.CreateBuilder<string>(3);
exact.Add("Dune");
exact.Add("Emma");
exact.Add("Walden");
ImmutableArray<string> moved = exact.MoveToImmutable();   // no copy: the builder hands over its array
Console.WriteLine($"moved:  {string.Join(", ", moved)}; builder now has {exact.Count} elements, Capacity {exact.Capacity}");

ImmutableArray<string>.Builder loose = ImmutableArray.CreateBuilder<string>(10);
loose.Add("Persuasion");
try
{
    loose.MoveToImmutable();                              // Count is 1, Capacity is 10
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"move:   {e.GetType().Name}: {e.Message}");
}
ImmutableArray<string> drained = loose.DrainToImmutable(); // copies if it must, then empties the builder
Console.WriteLine($"drain:  {drained.Length} element, builder has {loose.Count}");
