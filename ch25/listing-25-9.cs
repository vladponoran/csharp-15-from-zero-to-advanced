// Listing 25.9: constraints in overrides, and the default constraint
Printer printer = new LabelPrinter();
Console.WriteLine(printer.Show(1965));
Console.WriteLine(printer.Show("Dune"));
Console.WriteLine(printer.Maybe<string>(null));
Console.WriteLine(printer.Maybe(42));                  // T = int: T? is just int here

abstract class Printer
{
    public abstract string Show<T>(T value) where T : notnull;

    public virtual string Maybe<T>(T? value) => value?.ToString() ?? "(none)";   // unconstrained T?
}

class LabelPrinter : Printer
{
    // the constraint notnull is inherited; repeating it would be error CS0460
    public override string Show<T>(T value) => $"[{typeof(T).Name}] {value}";

    // without "where T : default", T? would mean Nullable<T> (errors CS0115 and CS0453)
    public override string Maybe<T>(T? value) where T : default => $"maybe: {base.Maybe(value)}";
}
