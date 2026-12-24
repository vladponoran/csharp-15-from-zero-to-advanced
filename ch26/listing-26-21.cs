// Listing 26.21: a priority queue
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var due = new PriorityQueue<string, DateOnly>();     // element, priority: the smallest date comes first
due.Enqueue("Dune (Ana)", new DateOnly(2027, 2, 10));
due.Enqueue("Emma (Ion)", new DateOnly(2027, 1, 20));
due.Enqueue("Walden (Maria)", new DateOnly(2027, 3, 1));
due.Enqueue("Ulysses (Dan)", new DateOnly(2027, 1, 27));

Console.Write("UnorderedItems: ");
foreach (var (loan, date) in due.UnorderedItems)    // the heap's array, in no useful order
{
    Console.Write($"{loan} ");
}
Console.WriteLine();

due.TryPeek(out string? first, out DateOnly firstDate);
Console.WriteLine($"Peek: {first} on {firstDate:yyyy-MM-dd}");
while (due.TryDequeue(out string? loan, out DateOnly date))
{
    Console.WriteLine($"  {date:yyyy-MM-dd} {loan}");
}

var sameDay = new PriorityQueue<string, int>();
foreach (string reader in new[] { "a", "b", "c", "d", "e", "f", "g", "h" })
{
    sameDay.Enqueue(reader, 1);                      // all with the same priority
}
Console.WriteLine($"equal priorities: {Drain(sameDay)}");

var fair = new PriorityQueue<string, (int Priority, int Order)>();
int order = 0;
foreach (string reader in new[] { "a", "b", "c", "d", "e", "f", "g", "h" })
{
    fair.Enqueue(reader, (1, order++));              // a sequence number breaks the ties
}
Console.WriteLine($"with an order:    {Drain(fair)}");

var largestFirst = new PriorityQueue<string, int>(new Descending());
largestFirst.Enqueue("small fine", 2);
largestFirst.Enqueue("large fine", 40);
largestFirst.Enqueue("medium fine", 10);
Console.WriteLine($"descending:       {Drain(largestFirst)}");

var removable = new PriorityQueue<string, int>();
removable.Enqueue("x", 3);
removable.Enqueue("y", 1);
removable.Enqueue("z", 2);
bool removed = removable.Remove("y", out string? element, out int priority);   // O(n): a search
Console.WriteLine($"Remove y:         {removed} (priority {priority}), left: {Drain(removable)}");

static string Drain<TPriority>(PriorityQueue<string, TPriority> queue)
{
    var parts = new List<string>();
    while (queue.TryDequeue(out string? element, out _))
    {
        parts.Add(element);
    }
    return string.Join(" ", parts);
}

sealed class Descending : IComparer<int>
{
    public int Compare(int x, int y) => y.CompareTo(x);
}
