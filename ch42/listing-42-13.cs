// Listing 42.13: characters that are escaped, and numbers that do not fit
#:property PublishAot=false
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
string title = "Plumb și <b>alte</b> \"poezii\" + 😀";
string careful = JsonSerializer.Serialize(title);
string letters = JsonSerializer.Serialize(title, new JsonSerializerOptions { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) });
string relaxed = JsonSerializer.Serialize(title, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
Console.WriteLine($"default: {careful}\nall:     {letters}\nrelaxed: {relaxed}");
Console.WriteLine($"the same after reading: {JsonSerializer.Deserialize<string>(careful) == title && JsonSerializer.Deserialize<string>(relaxed) == title}");

// Numbers: C# writes what it has, and the reader takes what fits
long big = 9_007_199_254_740_993;                                  // 2^53 + 1
Console.WriteLine($"long: {JsonSerializer.Serialize(big)}, read as a double: {(long)JsonSerializer.Deserialize<double>(JsonSerializer.Serialize(big))}");
Console.WriteLine($"decimal: {JsonSerializer.Deserialize<decimal>("12.50")}, double: {JsonSerializer.Deserialize<double>("12.50")}");
Console.WriteLine($"as text: {JsonSerializer.Serialize(big, new JsonSerializerOptions { NumberHandling = JsonNumberHandling.WriteAsString })}");
try
{
    JsonSerializer.Serialize(double.NaN);
}
catch (ArgumentException e)
{
    Console.WriteLine($"NaN: {e.GetType().Name}: {e.Message}");
}
Console.WriteLine(JsonSerializer.Serialize(double.NaN, new JsonSerializerOptions { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals }));
