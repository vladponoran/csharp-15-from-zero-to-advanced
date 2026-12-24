// Listing 6.20: details of culture-sensitive comparison
using System.Globalization;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

string crlf = "line\r\nnext";
Console.WriteLine($"IndexOf(\"\\n\") current culture: {crlf.IndexOf("\n")}");
Console.WriteLine($"IndexOf(\"\\n\", Ordinal):        {crlf.IndexOf("\n", StringComparison.Ordinal)}");
Console.WriteLine($"IndexOf('\\n') (char, ordinal):  {crlf.IndexOf('\n')}");

string softHyphen = "co\u00ADoperate";
Console.WriteLine($"with soft hyphen, culture Equals: {string.Equals(softHyphen, "cooperate", StringComparison.InvariantCulture)}, ordinal: {softHyphen == "cooperate"}");

CompareInfo inv = CultureInfo.InvariantCulture.CompareInfo;
CompareInfo ro = CultureInfo.GetCultureInfo("ro-RO").CompareInfo;
string cities = "Brașov, Iași, Timișoara";
Console.WriteLine($"Invariant, IgnoreNonSpace: Compare(Brasov, Brașov) = {inv.Compare("Brasov", "Brașov", CompareOptions.IgnoreNonSpace)}, IndexOf(Iasi) = {inv.IndexOf(cities, "Iasi", CompareOptions.IgnoreNonSpace)}");
Console.WriteLine($"Invariant, IgnoreNonSpace | IgnoreCase: IndexOf(IASI) = {inv.IndexOf(cities, "IASI", CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase)}");
Console.WriteLine($"ro-RO,     IgnoreNonSpace: Compare(Brasov, Brașov) = {ro.Compare("Brasov", "Brașov", CompareOptions.IgnoreNonSpace)}, IndexOf(Iasi) = {ro.IndexOf(cities, "Iasi", CompareOptions.IgnoreNonSpace)}");
Console.WriteLine($"Ordinal: IndexOf(Iasi) = {cities.IndexOf("Iasi", StringComparison.Ordinal)}");

string street = "Straße";
Console.WriteLine($"\"Straße\".ToUpper(): {street.ToUpper()}, ToUpperInvariant: {street.ToUpperInvariant()}");
Console.WriteLine($"Straße vs STRASSE, OrdinalIgnoreCase: {string.Equals(street, "STRASSE", StringComparison.OrdinalIgnoreCase)}");
Console.WriteLine($"Straße vs Strasse, InvariantCultureIgnoreCase: {string.Equals(street, "Strasse", StringComparison.InvariantCultureIgnoreCase)}");
Console.WriteLine($"Straße vs STRASSE, de-DE IgnoreCase: {CultureInfo.GetCultureInfo("de-DE").CompareInfo.Compare(street, "STRASSE", CompareOptions.IgnoreCase)}");
