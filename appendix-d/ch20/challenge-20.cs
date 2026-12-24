// Challenge: an immutable document with a history of changes and undo
Document doc = new Document("Records are useful.", []);
Document original = doc;
Console.WriteLine($"0: {doc.Text}");

doc = doc.Insert(12, "very ");
Console.WriteLine($"1: {doc.Text}");
doc = doc.Replace(0, "Records", "Tuples");
Console.WriteLine($"2: {doc.Text}");
doc = doc.Insert(doc.Text.Length - 1, " too");
Console.WriteLine($"3: {doc.Text}");
doc = doc.Delete(11, 5);
Console.WriteLine($"4: {doc.Text}");
doc = doc.Replace(doc.Text.Length - 4, "too.", "as well!");
Console.WriteLine($"5: {doc.Text}");
doc = doc.Insert(0, "In C#, ");
Console.WriteLine($"6: {doc.Text}");

Console.WriteLine("history:");
foreach (Change change in doc.History)
{
    Console.WriteLine($"  {change}");
}

Document back = doc;
while (back.History.Length > 0)
{
    back = back.Undo();
    Console.WriteLine($"undo -> {back.Text}");
}
Console.WriteLine($"same text as the original: {back.Text == original.Text}, equal documents: {back == original}");

Document again = new Document("Records are useful.", []).Insert(12, "very ");
Console.WriteLine($"same edits, separate objects: {again == original.Insert(12, "very ")}");

closed record Change;

sealed record Inserted(int Position, string Text) : Change;

sealed record Deleted(int Position, int Length, string Removed) : Change;

sealed record Replaced(int Position, string Old, string New) : Change;

record Document(string Text, Change[] History)
{
    public Document Insert(int position, string text)
    {
        return Apply(new Inserted(position, text), Text.Insert(position, text));
    }

    public Document Delete(int position, int length)
    {
        return Apply(new Deleted(position, length, Text.Substring(position, length)), Text.Remove(position, length));
    }

    public Document Replace(int position, string old, string replacement)
    {
        if (string.CompareOrdinal(Text, position, old, 0, old.Length) != 0)
        {
            throw new ArgumentException($"'{old}' is not at position {position}.");
        }
        string text = Text.Remove(position, old.Length).Insert(position, replacement);
        return Apply(new Replaced(position, old, replacement), text);
    }

    public Document Undo()
    {
        Change last = History[^1];
        string text = last switch
        {
            Inserted i => Text.Remove(i.Position, i.Text.Length),
            Deleted d => Text.Insert(d.Position, d.Removed),
            Replaced r => Text.Remove(r.Position, r.New.Length).Insert(r.Position, r.Old),
        };
        return this with { Text = text, History = History[..^1] };
    }

    public virtual bool Equals(Document? other)
    {
        if (other is null || EqualityContract != other.EqualityContract
            || Text != other.Text || History.Length != other.History.Length)
        {
            return false;
        }
        for (int i = 0; i < History.Length; i++)
        {
            if (History[i] != other.History[i])
            {
                return false;
            }
        }
        return true;
    }

    public override int GetHashCode()
    {
        int hash = Text.GetHashCode();
        foreach (Change change in History)
        {
            hash = HashCode.Combine(hash, change);
        }
        return hash;
    }

    private Document Apply(Change change, string text)
    {
        return this with { Text = text, History = [.. History, change] };
    }
}
