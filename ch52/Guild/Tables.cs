// Listing 52.9: three tables of a database, as a tool has written them
public record union(int Id, string Name, double Fee);
public record payment(int UnionId, string Amount);
public record closed(int UnionId, string Reason);
