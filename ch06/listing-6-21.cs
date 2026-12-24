// Listing 6.21: StringBuilder
using System.Text;

StringBuilder builder = new();
builder.Append("Shopping list");
builder.AppendLine(":");
foreach (string item in new[] { "bread", "milk", "apples" })
{
    builder.Append("- ").AppendLine(item);
}
builder.Insert(0, ">> ");
builder.Replace("milk", "oat milk");
builder.Append($"Total: {3} items");

string result = builder.ToString();
Console.WriteLine(result);
Console.WriteLine($"Length: {builder.Length}, Capacity: {builder.Capacity}");

builder.Clear();
builder.Append('x', 5).Append(42).Append(true);
Console.WriteLine(builder);
builder[0] = 'X';
builder.Length = 3;
Console.WriteLine(builder);
