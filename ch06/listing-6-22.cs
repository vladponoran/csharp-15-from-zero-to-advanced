// Listing 6.22: more StringBuilder members
using System.Globalization;
using System.Text;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

StringBuilder sb = new(capacity: 100);
Console.WriteLine($"Initial capacity: {sb.Capacity}");
sb.EnsureCapacity(500);
Console.WriteLine($"After EnsureCapacity(500): {sb.Capacity}");

sb.AppendFormat("{0,-8}|{1,6:F2}", "price", 9.5).AppendLine();
sb.AppendJoin(", ", ["red", "green", "blue"]).AppendLine();
sb.AppendJoin('-', 2026, 12, 15).AppendLine();
Console.Write(sb);

const int Count = 1000;
StringBuilder direct = new(Count * 16);
long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Count; i++)
{
    direct.Append($"item {i}; ");
}
long handlerBytes = GC.GetAllocatedBytesForCurrentThread() - before;

StringBuilder viaString = new(Count * 16);
before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Count; i++)
{
    string piece = string.Format("item {0}; ", i);
    viaString.Append(piece);
}
long stringBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"Same text: {direct.ToString() == viaString.ToString()}");
Console.WriteLine($"Append($\"...\"):            about {handlerBytes / 1000.0:F0} KB allocated");
Console.WriteLine($"Append(string.Format(...)): about {stringBytes / 1000.0:F0} KB allocated");

StringBuilder a = new("same"), b = new("same");
Console.WriteLine($"a == b: {a == b}, a.Equals(b): {a.Equals(b)}, a.ToString() == b.ToString(): {a.ToString() == b.ToString()}");
