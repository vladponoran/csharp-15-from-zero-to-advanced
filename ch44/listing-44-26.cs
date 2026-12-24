// Listing 44.26: what the generator says about a pattern
#:property EmitCompilerGeneratedFiles=true
#:property CompilerGeneratedFilesOutputPath=generated-44-26
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = Encoding.UTF8;

// The compiler has written the file next to this one. The program does not need it, and it can be deleted
string file = Directory.GetFiles("generated-44-26", "RegexGenerator.g.cs", SearchOption.AllDirectories).Single();
string code = File.ReadAllText(file);
Console.WriteLine($"{Path.GetFileName(file)}: more than 200 lines: {code.Count(c => c == '\n') > 200}");

foreach (Match m in Regex.Matches(code, "/// (○ .*?)<br/>"))       // the explanation, line by line
{
    Console.WriteLine(m.Groups[1].Value);
}
Console.WriteLine($"methods: {string.Join(", ", Regex.Matches(code, @"\bbool (Try\w+)\(").Select(m => m.Groups[1].Value))}");

static partial class Patterns
{
    [GeneratedRegex(@"\b97[89]-?[0-9]{10}\b")]
    public static partial Regex Isbn { get; }
}
