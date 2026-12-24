// Exercise 42.2: what has changed between two documents?
using System.Text.Json.Nodes;

string before = """
    { "library": "North", "open": true, "fee": 1.50, "shelves": [ { "name": "A3", "books": ["Dune", "Emma"] }, { "name": "B1", "books": [] } ], "note": null }
    """;
string after = """
    { "open": true, "library": "South", "fee": 1.5, "shelves": [ { "name": "A3", "books": ["Dune", "Kim", "Ulysses"] }, { "books": {}, "name": "B1" } ], "phone": "0722" }
    """;
foreach (string difference in Compare(JsonNode.Parse(before), JsonNode.Parse(after)))
{
    Console.WriteLine(difference);
}
Console.WriteLine($"with itself: {Compare(JsonNode.Parse(before), JsonNode.Parse(before)).Count()}");

static IEnumerable<string> Compare(JsonNode? left, JsonNode? right, string path = "$")
{
    switch (left, right)
    {
        case (JsonObject a, JsonObject b):
            foreach (var (name, value) in a)
            {
                string child = $"{path}.{name}";
                if (!b.TryGetPropertyValue(name, out JsonNode? other))
                {
                    yield return $"- {child}: {Text(value)}";
                    continue;
                }
                foreach (string difference in Compare(value, other, child))
                {
                    yield return difference;
                }
            }
            foreach (var (name, value) in b.Where(p => !a.ContainsKey(p.Key)))
            {
                yield return $"+ {path}.{name}: {Text(value)}";
            }
            break;
        case (JsonArray a, JsonArray b):
            for (int i = 0; i < Math.Max(a.Count, b.Count); i++)
            {
                string child = $"{path}[{i}]";
                if (i >= b.Count)
                {
                    yield return $"- {child}: {Text(a[i])}";
                }
                else if (i >= a.Count)
                {
                    yield return $"+ {child}: {Text(b[i])}";
                }
                else
                {
                    foreach (string difference in Compare(a[i], b[i], child))
                    {
                        yield return difference;
                    }
                }
            }
            break;
        default:
            if (!JsonNode.DeepEquals(left, right))
            {
                yield return $"~ {path}: {Text(left)} -> {Text(right)}";
            }
            break;
    }
}

static string Text(JsonNode? node) => node?.ToJsonString() ?? "null";
