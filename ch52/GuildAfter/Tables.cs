// Listing 52.14: the tables with names that C# will never need, and the answers of the archive
public record Guild(int Id, string Name, decimal Fee);
public record Payment(int GuildId, decimal Amount);
public record Departure(int GuildId, string Reason);

public closed record Standing;
public sealed record Settled : Standing;
public sealed record Owes(decimal Amount) : Standing;
public sealed record Gone(string Reason) : Standing;
