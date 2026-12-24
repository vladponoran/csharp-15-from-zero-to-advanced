// Listing 18.10: one implicit and one explicit implementation; members kept out of the class's public API
Reader reader = new Reader("12 apples and 7 pears");

string word = reader.Next();                    // the public method: ITextSource.Next
int number = ((INumberSource)reader).Next();    // the explicit one: INumberSource.Next
Console.WriteLine($"word: \"{word}\", next number: {number}");
Console.WriteLine($"position: {reader.Position}");

IResettable resettable = reader;
resettable.Reset();                             // possible only through the interface
Console.WriteLine($"after Reset, position: {reader.Position}, next word: \"{reader.Next()}\"");

interface ITextSource
{
    string Next();                              // the next word
}

interface INumberSource
{
    int Next();                                 // the next whole number
}

interface IResettable
{
    void Reset();
}

class Reader(string text) : ITextSource, INumberSource, IResettable
{
    private readonly string[] words = text.Split(' ');

    public int Position { get; private set; }

    public string Next() => words[Position++];  // implicit: implements ITextSource.Next

    int INumberSource.Next()                    // explicit: the return type differs
    {
        while (true)                            // skips words until one is a number
        {
            string current = words[Position++];
            if (int.TryParse(current, out int value))
            {
                return value;
            }
        }
    }

    void IResettable.Reset() => Position = 0;   // explicit: not part of Reader's own API
}
