namespace Lectern;

// Something that did not work, in words that a person at the desk understands.
public sealed record Problem(string Message);

public union Result<T>(T, Problem) where T : notnull;
