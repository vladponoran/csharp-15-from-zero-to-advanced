// Exercise 51.4: it works on my computer
using System.Reflection;

string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
string settings = Path.Combine(folder, "color.txt");
string color = File.Exists(settings) ? File.ReadAllText(settings).Trim() : "Red";
Type type = Type.GetType(color + "Pen") ?? throw new InvalidOperationException($"there is no {color}Pen");
var pen = (IPen)Activator.CreateInstance(type)!;
Console.WriteLine(pen.Write("hello"));

public interface IPen { string Write(string text); }
public class RedPen : IPen { public string Write(string text) => $"<red>{text}</red>"; }
public class BluePen : IPen { public string Write(string text) => $"<blue>{text}</blue>"; }
