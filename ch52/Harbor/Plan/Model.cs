// Listing 52.3: what can arrive in the harbor, and what the harbor can answer
public closed record Ship(string Name, int Length, double Draft);
public sealed record Ferry(string Name, int Length, double Draft, int Cars) : Ship(Name, Length, Draft);
public sealed record Freighter(string Name, int Length, double Draft, int Containers) : Ship(Name, Length, Draft);
public sealed record Yacht(string Name, int Length, double Draft) : Ship(Name, Length, Draft);

public sealed record Arrival(Ship Ship, int Hour, int Hours);
public sealed record Cancellation(string Name);
public union Message(Arrival, Cancellation, string);        // a string is a note for the staff

public sealed record Mooring(Ship Ship, string Berth, int From, int To);

public closed record Refusal;
public sealed record TooLong(int Longest) : Refusal;
public sealed record TooDeep(double Draft) : Refusal;
public sealed record NoPlace(int First, int Last) : Refusal;

public union Answer(Mooring, Refusal);
