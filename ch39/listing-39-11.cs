// Listing 39.11: TryEnter gives up after a while
var printer = new Printer();
Task report = Task.Run(() => printer.Print("the annual report", 400));
Thread.Sleep(100);                                             // the report has begun

Console.WriteLine($"at once:       {printer.TryPrint("a label", TimeSpan.Zero)}");
Console.WriteLine($"within 100 ms: {printer.TryPrint("a letter", TimeSpan.FromMilliseconds(100))}");
Console.WriteLine($"within 5 s:    {printer.TryPrint("an invoice", TimeSpan.FromSeconds(5))}");
await report;

class Printer
{
    private readonly Lock gate = new();

    public void Print(string document, int milliseconds)
    {
        lock (gate)
        {
            Thread.Sleep(milliseconds);
            Console.WriteLine($"  printed: {document}");
        }
    }

    public bool TryPrint(string document, TimeSpan patience)
    {
        if (!gate.TryEnter(patience))
        {
            return false;                                      // not entered, so there is nothing to leave
        }
        try
        {
            Print(document, 10);                               // enters the same lock again
            return true;
        }
        finally
        {
            gate.Exit();
        }
    }
}
