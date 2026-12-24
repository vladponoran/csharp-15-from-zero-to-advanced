using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;

// The file is next to the program, and not in the folder in which somebody has started it
string path = Path.Combine(AppContext.BaseDirectory, "greetings.json");
var greetings = JsonSerializer.Deserialize(File.ReadAllText(path), Texts.Default.DictionaryStringString)!;
string town = args is [var first, ..] ? first : "Rome";
Console.WriteLine($"Greetings from {town}! {greetings.GetValueOrDefault(town, "We have no words.")}");

if (args is [_, "--about"])
{
    Console.WriteLine($"version {typeof(Texts).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");
    Console.WriteLine($"{RuntimeInformation.FrameworkDescription} on {RuntimeInformation.RuntimeIdentifier}");
    Console.WriteLine($".NET comes from {(File.Exists(Path.Combine(AppContext.BaseDirectory, "coreclr.dll")) ? "this folder" : "somewhere else, or it is a part of the program")}");
    Console.WriteLine($"JIT compiler: {(RuntimeFeature.IsDynamicCodeCompiled ? "yes" : "no")}");
}

[JsonSerializable(typeof(Dictionary<string, string>))]
internal sealed partial class Texts : JsonSerializerContext;
