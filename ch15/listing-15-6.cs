// Listing 15.6: a static field is a root: what it refers to lives as long as the program
using System.Runtime.CompilerServices;

WeakReference[] watches = OpenDocuments();
GC.Collect();                                       // only for the demonstration
Report("after the method returned", watches);

Registry.Clear();
GC.Collect();
Report("after Registry.Clear()", watches);

[MethodImpl(MethodImplOptions.NoInlining)]          // its locals must disappear when it returns
static WeakReference[] OpenDocuments()
{
    Document report = new Document("report");
    Document draft = new Document("draft");
    Registry.Add(report);                           // stored in a static array
    return [new WeakReference(report), new WeakReference(draft)];
}

static void Report(string label, WeakReference[] watches)
{
    Console.WriteLine($"{label}: report alive = {watches[0].IsAlive}, draft alive = {watches[1].IsAlive}, " +
        $"registered = {Registry.Count}");
}

class Document
{
    private readonly string name;

    public Document(string name)
    {
        this.name = name;
    }

    public string Name => name;
}

class Registry
{
    private static Document?[] documents = new Document?[4];
    private static int count;

    public static int Count => count;

    public static void Add(Document document)
    {
        documents[count] = document;
        count++;
    }

    public static void Clear()
    {
        Array.Clear(documents);                     // removes the references, not the array
        count = 0;
    }
}
