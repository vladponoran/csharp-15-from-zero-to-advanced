// Listing 49.31: what the tests have not executed
using System.Xml.Linq;

XDocument report = XDocument.Load(args[0]);
Console.WriteLine($"lines {Percent(report.Root!, "line-rate")}, branches {Percent(report.Root!, "branch-rate")}");

foreach (XElement file in report.Descendants("class"))
{
    string path = (string)file.Attribute("filename")!;
    string[] source = File.ReadAllLines(path);
    Console.WriteLine($"{Path.GetFileName(path)}: lines {Percent(file, "line-rate")}, branches {Percent(file, "branch-rate")}");

    foreach (XElement line in file.Elements("lines").Elements("line"))
    {
        int number = (int)line.Attribute("number")!;
        string? branches = (string?)line.Attribute("condition-coverage");
        string? remark = (int)line.Attribute("hits")! == 0 ? "never"
            : branches?.StartsWith("100%") == false ? $"branches {branches}"
            : null;
        if (remark is not null)
        {
            Console.WriteLine($"  {number,3} {remark,-20} {source[number - 1].Trim()}");
        }
    }
}

static string Percent(XElement element, string name) => $"{100 * (double)element.Attribute(name)!:F0}%";
