// Exercise 27.3: validating codes with frozen collections
using System.Collections.Frozen;

var names = new Dictionary<string, string>
{
    ["en"] = "English",
    ["ro"] = "Romanian",
    ["fr"] = "French",
    ["de"] = "German",
};
FrozenDictionary<string, string> languages = names.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
FrozenSet<string> retired = [with(StringComparer.OrdinalIgnoreCase), "mo", "sh"];

string[] requests = ["RO", "en", "mo", "xx", "De"];
foreach (string code in requests)
{
    Console.WriteLine($"{code,-3} -> {Check(code)}");
}
names["xx"] = "Unknown";                                       // the frozen copy is not affected
Console.WriteLine($"xx after changing the source: {Check("xx")}");

string Check(string code)
{
    if (retired.Contains(code))
    {
        return "retired code";
    }
    return languages.TryGetValue(code, out string? name) ? name : "not a language code";
}
