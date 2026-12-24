// Listing 13.4: overloads with class-type parameters, and null arguments
Printer printer = new Printer();
Label label = new Label("fragile");

printer.Print(label);                               // exact match: Print(Label)
printer.Print("plain text");                        // exact match: Print(string)
printer.Print(42);                                  // no int overload: object is the only candidate
object boxed = label;
printer.Print(boxed);                               // the static type is object: Print(object)
printer.Print((Label?)null);                        // a cast picks the overload for null
printer.Print((string?)null);
printer.Print(null as object);

Logger logger = new Logger();
logger.Log(null);                                   // string is more specific than object: no ambiguity

class Label
{
    public readonly string Text;

    public Label(string text)
    {
        Text = text;
    }
}

class Printer
{
    public void Print(string? text) => Console.WriteLine($"Print(string): {text ?? "null"}");

    public void Print(Label? label) => Console.WriteLine($"Print(Label): {label?.Text ?? "null"}");

    public void Print(object? value) => Console.WriteLine($"Print(object): {value ?? "null"}");
}

class Logger
{
    public void Log(object? value) => Console.WriteLine("Log(object)");

    public void Log(string? text) => Console.WriteLine("Log(string)");
}
