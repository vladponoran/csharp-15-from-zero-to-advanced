// Exercise 30.5: undo for an ObservableCollection, built from its CollectionChanged events
using System.Collections.ObjectModel;
using System.Collections.Specialized;

var list = new ObservableCollection<string>();
var history = new UndoHistory<string>(list);

list.Add("Dune");
list.Add("Emma");
list.Insert(0, "Walden");
list[1] = "Dune Messiah";
list.Move(0, 2);
list.RemoveAt(0);
Console.WriteLine($"after 6 changes: {string.Join(", ", list)} ({history.Count} to undo)");

while (history.Undo())
{
    Console.WriteLine($"undo -> [{string.Join(", ", list)}]");
}

list.Add("Persuasion");
list.Clear();
Console.WriteLine($"after Clear: {history.Count} to undo; Undo() returned {history.Undo()}");

sealed class UndoHistory<T>
{
    private readonly ObservableCollection<T> list;
    private readonly Stack<Action> undo = new();
    private bool undoing;

    public UndoHistory(ObservableCollection<T> list)
    {
        this.list = list;
        list.CollectionChanged += Record;
    }

    public int Count => undo.Count;

    public bool Undo()
    {
        if (!undo.TryPop(out Action? action))
        {
            return false;
        }
        undoing = true;                                   // the reverting changes raise events too
        try
        {
            action();
        }
        finally
        {
            undoing = false;
        }
        return true;
    }

    private void Record(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (undoing)
        {
            return;
        }
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                int added = e.NewStartingIndex;
                undo.Push(() => list.RemoveAt(added));
                break;
            case NotifyCollectionChangedAction.Remove:
                int removed = e.OldStartingIndex;
                T oldItem = (T)e.OldItems![0]!;
                undo.Push(() => list.Insert(removed, oldItem));
                break;
            case NotifyCollectionChangedAction.Replace:
                int replaced = e.NewStartingIndex;
                T previous = (T)e.OldItems![0]!;
                undo.Push(() => list[replaced] = previous);
                break;
            case NotifyCollectionChangedAction.Move:
                int from = e.OldStartingIndex, to = e.NewStartingIndex;
                undo.Push(() => list.Move(to, from));
                break;
            case NotifyCollectionChangedAction.Reset:
                undo.Clear();                             // the old items are not in the event: history ends here
                break;
        }
    }
}
