// Listing 52.15: the archive decides, the program only shows
public class Archive
{
    private readonly List<Guild> guilds =
        [new(1, "Weavers", 19.99m), new(2, "Smiths", 4.35m), new(3, "Potters", 1.23m), new(4, "Coopers", 12.5m), new(5, "Dyers", 8m)];
    private readonly List<Payment> payments = [new(1, 19.99m), new(2, 4.35m), new(3, 1.23m), new(5, 3.5m)];
    private readonly List<Departure> departures = [new(4, "moved away")];

    public IReadOnlyList<Guild> Guilds => guilds;

    public Standing StandingOf(Guild guild)
    {
        if (departures.Find(d => d.GuildId == guild.Id) is Departure(_, var reason))
        {
            return new Gone(reason);
        }
        decimal open = guild.Fee - payments.Where(p => p.GuildId == guild.Id).Sum(p => p.Amount);
        return open > 0 ? new Owes(open) : new Settled();
    }
}
