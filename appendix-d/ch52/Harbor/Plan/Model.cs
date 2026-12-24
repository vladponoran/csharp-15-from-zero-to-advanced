// Exercise 52.2 (solution): a rescue boat and a question
public closed record Ship(string Name, int Length, double Draft);
public sealed record Ferry(string Name, int Length, double Draft, int Cars) : Ship(Name, Length, Draft);
public sealed record Freighter(string Name, int Length, double Draft, int Containers) : Ship(Name, Length, Draft);
public sealed record Yacht(string Name, int Length, double Draft) : Ship(Name, Length, Draft);
public sealed record RescueBoat(string Name, int Length, double Draft) : Ship(Name, Length, Draft);

public sealed record Arrival(Ship Ship, int Hour, int Hours);
public sealed record Cancellation(string Name);
public sealed record Question(string Berth, int Hour);
public union Message(Arrival, Cancellation, Question, string);        // a string is a note for the staff

public sealed record Mooring(Ship Ship, string Berth, int From, int To);

public closed record Refusal;
public sealed record TooLong(int Longest) : Refusal;
public sealed record TooDeep(double Draft) : Refusal;
public sealed record NoPlace(int First, int Last) : Refusal;

public union Answer(Mooring, Refusal);
