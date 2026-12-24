// Listing 23.25: which indexer an element access uses
Row row = new Row();

Console.WriteLine(row[1]);              // the instance indexer applies, and wins
Console.WriteLine(row["title"]);        // no instance indexer takes a string: extension
Console.WriteLine(row[2L]);             // a long does not convert to int: extension
Console.WriteLine(RowExtensions.get_Item(row, "title"));   // the generated static method

class Row
{
    public string this[int column] => $"instance this[int] for column {column}";
}

static class RowExtensions
{
    extension(Row row)
    {
        public string this[string name] => $"extension this[string] for '{name}'";
        public string this[long column] => $"extension this[long] for column {column}";
        public string this[short column] => "never used: the instance this[int] applies first";
    }
}
