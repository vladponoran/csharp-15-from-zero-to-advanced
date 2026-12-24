// Exercise 51.4: it works on every computer
string settings = Path.Combine(AppContext.BaseDirectory, "color.txt");
string color = File.Exists(settings) ? File.ReadAllText(settings).Trim() : "Red";
IPen pen = Pens.Create(color);
Console.WriteLine(pen.Write("hello"));

public interface IPen { string Write(string text); }
public class RedPen : IPen { public string Write(string text) => $"<red>{text}</red>"; }
public class BluePen : IPen { public string Write(string text) => $"<blue>{text}</blue>"; }

public static class Pens
{
    // A list that the compiler can read. Whoever writes a new pen adds a line here.
    public static IPen Create(string color) => color switch
    {
        "Red" => new RedPen(),
        "Blue" => new BluePen(),
        _ => throw new InvalidOperationException($"there is no {color} pen"),
    };
}
