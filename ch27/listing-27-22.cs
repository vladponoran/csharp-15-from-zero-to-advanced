// Listing 27.22: what a collection type needs before collection expressions accept it
using System.Collections;
using System.Runtime.CompilerServices;

NotEnumerable a = ["Dune"];                       // has Add, but no IEnumerable
WrongName b = ["Dune"];                           // the attribute names a method that does not exist
SpanFirst c = ["Dune"];                           // the span is not the last parameter
NoEnumerator d = ["Dune"];                        // a builder, but no GetEnumerator
GoodTags e = [with(3), "Dune"];                   // no Create method takes an int before the span

class NotEnumerable
{
    public void Add(string item) { }
}

[CollectionBuilder(typeof(WrongName), "Build")]
class WrongName : IEnumerable<string>
{
    public static WrongName Create(ReadOnlySpan<string> items) => new();
    public IEnumerator<string> GetEnumerator() => throw new NotImplementedException();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

[CollectionBuilder(typeof(SpanFirst), "Create")]
class SpanFirst : IEnumerable<string>
{
    public static SpanFirst Create(ReadOnlySpan<string> items, int limit) => new();
    public IEnumerator<string> GetEnumerator() => throw new NotImplementedException();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

[CollectionBuilder(typeof(NoEnumerator), "Create")]
class NoEnumerator
{
    public static NoEnumerator Create(ReadOnlySpan<string> items) => new();
}

[CollectionBuilder(typeof(GoodTags), "Create")]
class GoodTags : IEnumerable<string>
{
    public static GoodTags Create(ReadOnlySpan<string> items) => new();
    public static GoodTags Create(IComparer<string> comparer, ReadOnlySpan<string> items) => new();
    public IEnumerator<string> GetEnumerator() => throw new NotImplementedException();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
