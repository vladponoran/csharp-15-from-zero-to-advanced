// Listing 22.29: union members on a nested interface
using System.Runtime.CompilerServices;

Grade passed = 8;                                    // Create(int) is called
Grade absent = "absent";                             // Create(string) is called
Grade made = Grade.IUnionMembers.Create(10);         // the factory, called directly

foreach (Grade grade in new[] { passed, absent, made })
{
    string text = grade switch
    {
        int mark when mark >= 5 => $"passed with {mark}",
        int mark => $"failed with {mark}",
        string reason => $"no grade: {reason}",
    };
    Console.WriteLine($"{text} (created by {grade.CreatedBy})");
}

[Union]
public readonly struct Grade : Grade.IUnionMembers
{
    private readonly object? value;

    private Grade(object? value, string createdBy) => (this.value, CreatedBy) = (value, createdBy);

    public string CreatedBy { get; }                 // an ordinary member, not a union member

    // The compiler looks for the union members here, and only here
    public interface IUnionMembers
    {
        static Grade Create(int value) => value is >= 1 and <= 10
            ? new Grade(value, "Create(int)")
            : throw new ArgumentOutOfRangeException(nameof(value), "a mark is from 1 to 10");

        static Grade Create(string value) => new Grade(value, "Create(string)");

        object? Value { get; }
    }

    object? IUnionMembers.Value => value;
}
