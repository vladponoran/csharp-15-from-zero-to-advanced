using System.Text.Json.Serialization;

namespace Lectern;

// What the library owns, as an idea and not as an object on a shelf. The author stands here as on the cover, also if there are two.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Book), "book")]
[JsonDerivedType(typeof(AudioBook), "audiobook")]
[JsonDerivedType(typeof(Game), "game")]
public closed record Title(Ean Ean, string Name, int Year);

// Language came later: null means that nobody has written it down.
public sealed record Book(Ean Ean, string Name, int Year, string Author, int Pages, string? Language = null) : Title(Ean, Name, Year);

public sealed record AudioBook(Ean Ean, string Name, int Year, string Author, string Reader, int Minutes) : Title(Ean, Name, Year);

public sealed record Game(Ean Ean, string Name, int Year, int MinPlayers, int MaxPlayers) : Title(Ean, Name, Year);
