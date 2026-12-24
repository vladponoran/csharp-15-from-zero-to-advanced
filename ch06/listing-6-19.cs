// Listing 6.19: when culture changes the result
using System.Globalization;
Console.OutputEncoding = System.Text.Encoding.UTF8;

CultureInfo turkish = CultureInfo.GetCultureInfo("tr-TR");
CultureInfo english = CultureInfo.GetCultureInfo("en-US");

string file = "photo.GIF";
Console.WriteLine($"\"i\".ToUpper(en-US) = {"i".ToUpper(english)}, \"i\".ToUpper(tr-TR) = {"i".ToUpper(turkish)}");
Console.WriteLine($"\"I\".ToLower(tr-TR) = {"I".ToLower(turkish)}");

CultureInfo.CurrentCulture = turkish;
Console.WriteLine($"Current culture tr-TR, file.ToLower() = {file.ToLower()}, EndsWith(\".gif\"): {file.ToLower().EndsWith(".gif")}");
Console.WriteLine($"ToLowerInvariant: {file.ToLowerInvariant()}, EndsWith(\".gif\"): {file.ToLowerInvariant().EndsWith(".gif")}");
Console.WriteLine($"EndsWith with OrdinalIgnoreCase: {file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase)}");

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ro-RO");
double parsed = double.Parse("3,5");
Console.WriteLine($"ro-RO: \"3,5\" parses as {parsed.ToString(CultureInfo.InvariantCulture)}, 3.5 prints as {3.5}");
Console.WriteLine($"Invariant always uses a dot: {3.5.ToString(CultureInfo.InvariantCulture)}");
CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
Console.WriteLine($"CurrentCulture: {CultureInfo.CurrentCulture.Name}, CurrentUICulture: {CultureInfo.CurrentUICulture.Name}");
