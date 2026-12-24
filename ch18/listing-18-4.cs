// Listing 18.4: init and set accessors cannot replace each other
interface IRecord
{
    string Code { get; init; }                  // may be set only during initialization
}

interface IEditable
{
    string Code { get; set; }                   // may be set at any time
}

interface IReadable
{
    string Code { get; }                        // no setter required
}

class Card : IRecord
{
    public string Code { get; set; } = "";      // set for init: refused
}

class Note : IEditable
{
    public string Code { get; init; } = "";     // init for set: refused
}

class Label : IReadable
{
    public string Code { get; init; } = "";     // an extra init accessor: allowed
}
