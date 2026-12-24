// Listing 6.18: equality pitfalls and hash codes
string text = "C# 15";
string built = string.Concat("C# ", 15.ToString());
object boxed = built;

Console.WriteLine($"text == built:          {text == built}");
#pragma warning disable CS0252
Console.WriteLine($"boxed == text (object): {boxed == text}");
#pragma warning restore CS0252
Console.WriteLine($"boxed.Equals(text):     {boxed.Equals(text)}");
Console.WriteLine($"(string)boxed == text:  {(string)boxed == text}");
Console.WriteLine($"Equals(boxed, text):    {Equals(boxed, text)}");

Console.WriteLine($"\"apple\" < \"banana\" via CompareTo: {"apple".CompareTo("banana") < 0}");

int h1 = text.GetHashCode();
int h2 = built.GetHashCode();
int h3 = "c# 15".GetHashCode();
Console.WriteLine($"hash of text:  {h1}");
Console.WriteLine($"equal strings, equal hashes: {h1 == h2}; different case: {h1 == h3}");
Console.WriteLine($"OrdinalIgnoreCase hashes equal: {StringComparer.OrdinalIgnoreCase.GetHashCode(text) == StringComparer.OrdinalIgnoreCase.GetHashCode("c# 15")}");
