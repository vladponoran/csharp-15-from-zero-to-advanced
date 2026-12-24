#!/usr/bin/env dotnet
#:property PublishAot=false
#:property Optimize=true
// Listing 47.21: what reflection costs
using System.Diagnostics;
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Book[] books = [.. Enumerable.Range(0, 1_000).Select(i => new Book($"volume {i}", 1000 + i))];
PropertyInfo property = typeof(Book).GetProperty("Year")!;
MethodInvoker invoker = MethodInvoker.Create(property.GetMethod!);
var getter = property.GetMethod!.CreateDelegate<Func<Book, int>>();

Measure("direct", () => { int sum = 0; foreach (Book book in books) { sum += book.Year; } return sum; });
Measure("a delegate from the method", () => { int sum = 0; foreach (Book book in books) { sum += getter(book); } return sum; });
Measure("MethodInvoker", () => { int sum = 0; foreach (Book book in books) { sum += (int)invoker.Invoke(book)!; } return sum; });
Measure("PropertyInfo, kept", () => { int sum = 0; foreach (Book book in books) { sum += (int)property.GetValue(book)!; } return sum; });
Measure("PropertyInfo, searched each time", () =>
{
    int sum = 0;
    foreach (Book book in books)
    {
        sum += (int)book.GetType().GetProperty("Year")!.GetValue(book)!;
    }
    return sum;
});

void Measure(string name, Func<int> readAll)
{
    double best = double.MaxValue;
    long bytes = 0;
    long begin = Stopwatch.GetTimestamp();
    while (Stopwatch.GetElapsedTime(begin).TotalSeconds < 0.5) // the first rounds are slower, so the best one counts
    {
        long before = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
        GC.KeepAlive(readAll());
        best = Math.Min(best, Stopwatch.GetElapsedTime(start).TotalNanoseconds / books.Length);
        bytes = (GC.GetAllocatedBytesForCurrentThread() - before) / books.Length;
    }
    Console.WriteLine($"{name,-33} {best,5:F1} ns, {bytes,3} bytes");
}

record Book(string Title, int Year);
