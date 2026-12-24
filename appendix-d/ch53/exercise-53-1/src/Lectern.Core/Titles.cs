using System.Text.Json.Serialization;

namespace Lectern;

// What the library owns, as an idea and not as an object on a shelf. The author stands here as on the cover, also if there are two.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Book), "book")]
[JsonDerivedType(typeof(AudioBook), "audiobook")]
[JsonDerivedType(typeof(Game), "game")]
[JsonDerivedType(typeof(Film), "film")]
public closed record Title(Ean Ean, string Name, int Year);

public sealed record Book(Ean Ean, string Name, int Year, string Author, int Pages) : Title(Ean, Name, Year);

public sealed record AudioBook(Ean Ean, string Name, int Year, string Author, string Reader, int Minutes) : Title(Ean, Name, Year);

public sealed record Game(Ean Ean, string Name, int Year, int MinPlayers, int MaxPlayers) : Title(Ean, Name, Year);

public sealed record Film(Ean Ean, string Name, int Year, string Director, int Minutes) : Title(Ean, Name, Year);
