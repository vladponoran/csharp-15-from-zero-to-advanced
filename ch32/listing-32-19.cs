// Listing 32.19: how much of its source each operator reads before its first result
int reads = 0;
IEnumerable<int> Source()                  // ten numbers, counting every read
{
    for (int i = 1; i <= 10; i++)
    {
        reads++;
        yield return i;
    }
}
int[] few = [1, 5];

Console.WriteLine("deferred operators: reads at the call, reads before the first result");
Deferred("GroupBy", s => s.GroupBy(x => x % 3));
Deferred("CountBy", s => s.CountBy(x => x % 3));
Deferred("Distinct", s => s.Distinct());
Deferred("Union", s => s.Union(few));
Deferred("Intersect", s => s.Intersect([3]));
Deferred("Except", s => s.Except(few));
Deferred("x.Except(source)", s => few.Except(s));
Deferred("Join (outer)", s => s.Join(few, x => x, y => y, (x, y) => x));
Deferred("x.Join(source)", s => few.Join(s, x => x, y => y, (x, y) => x));
Deferred("Zip", s => s.Zip(few));
Deferred("Chunk(3)", s => s.Chunk(3));
Deferred("Skip(4)", s => s.Skip(4));
Deferred("SkipWhile(< 6)", s => s.SkipWhile(x => x < 6));
Deferred("SkipLast(2)", s => s.SkipLast(2));
Deferred("TakeLast(2)", s => s.TakeLast(2));
Deferred("Take(^3..)", s => s.Take(^3..));
Deferred("Index", s => s.Index());
Deferred("Concat", s => s.Concat(few));
Deferred("Shuffle", s => s.Shuffle());

Console.WriteLine("immediate operators: reads in total");
Immediate("First(> 3)", s => s.First(x => x > 3));
Immediate("Any(> 3)", s => s.Any(x => x > 3));
Immediate("All(< 3)", s => s.All(x => x < 3));
Immediate("Contains(4)", s => s.Contains(4));
Immediate("ElementAt(4)", s => s.ElementAt(4));
Immediate("SequenceEqual", s => s.SequenceEqual([1, 2, 9]));
Immediate("Last()", s => s.Last());
Immediate("Sum()", s => s.Sum());
Immediate("ToLookup", s => s.ToLookup(x => x % 3));

void Deferred<T>(string name, Func<IEnumerable<int>, IEnumerable<T>> op)
{
    reads = 0;
    IEnumerable<T> query = op(Source());
    int atCall = reads;
    using IEnumerator<T> e = query.GetEnumerator();
    e.MoveNext();
    Console.WriteLine($"  {name,-17}{atCall,3}{reads,4}");
}

void Immediate<T>(string name, Func<IEnumerable<int>, T> op)
{
    reads = 0;
    op(Source());
    Console.WriteLine($"  {name,-17}{reads,7}");
}
