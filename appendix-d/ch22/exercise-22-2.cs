// Exercise 22.2: a JSON-like value as a recursive union
using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Json document = new JsonArray([
    "Dune",
    1965,
    true,
    JsonNull.Instance,
    new JsonArray(["Herbert", 4.5, new JsonArray([])]),
]);

Console.WriteLine(Render(document));
Console.WriteLine($"values: {CountValues(document)}, depth: {Depth(document)}");
Console.WriteLine(Render("a \"quoted\" title"));

static string Render(Json value) => value switch
{
    JsonNull => "null",
    bool b => b ? "true" : "false",
    double d => d.ToString("R"),
    string s => "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"",
    JsonArray array => RenderArray(array),
    null => "null",                 // an empty union is written as null too
};

static string RenderArray(JsonArray array)
{
    StringBuilder text = new StringBuilder("[");
    for (int i = 0; i < array.Items.Length; i++)
    {
        if (i > 0) text.Append(", ");
        text.Append(Render(array.Items[i]));
    }
    return text.Append(']').ToString();
}

static int CountValues(Json value)
{
    if (value is not JsonArray array) return 1;
    int count = 1;                  // the array itself
    foreach (Json item in array.Items) count += CountValues(item);
    return count;
}

static int Depth(Json value)
{
    if (value is not JsonArray array) return 0;
    int deepest = 0;
    foreach (Json item in array.Items) deepest = Math.Max(deepest, Depth(item));
    return deepest + 1;
}

union Json(JsonNull, bool, double, string, JsonArray);

sealed record JsonNull
{
    public static readonly JsonNull Instance = new JsonNull();
    private JsonNull() { }
}

sealed record JsonArray(Json[] Items);
