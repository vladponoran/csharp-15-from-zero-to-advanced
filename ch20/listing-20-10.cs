// Listing 20.10: what a with expression may not do (this file does not compile)
Note note = new Note { Text = "call Ana" };
Note other = note with { Text = "call Ion" };    // a class: no with

Entry entry = new Entry("E-1", 3);
Entry e1 = entry with { Id = "E-2" };             // readonly field
Entry e2 = entry with { Count = 4 };              // get-only property
Entry e3 = entry with { Hidden = 1 };             // private member
Entry e4 = entry with { Count2 = 1, Count2 = 2 };  // the same member twice
Entry e5 = entry with { Count2 += 1 };            // only simple assignments

class Note
{
    public string Text { get; init; } = "";
}

record Entry
{
    public readonly string Id;
    private int Hidden;

    public Entry(string id, int count)
    {
        Id = id;
        Count = count;
        Hidden = count;
    }

    public int Count { get; }
    public int Count2 { get; init; }
    public int Peek() => Hidden;
}
