// Exercise 27.1: a view and a snapshot of the same list
using System.Collections.Immutable;
using System.Collections.ObjectModel;

var course = new Course("C# 15");
course.Enroll("Ana");
course.Enroll("Ion");

ReadOnlyCollection<string> view = course.Students;          // follows the course
ImmutableArray<string> before = course.Snapshot();          // frozen at this moment
course.Enroll("Maria");
course.Drop("Ana");

Console.WriteLine($"view:      {string.Join(", ", view)}");
Console.WriteLine($"snapshot:  {string.Join(", ", before)}");
Console.WriteLine($"same view: {ReferenceEquals(view, course.Students)}");
IReadOnlyList<string> exposed = course.Students;
Console.WriteLine($"is a List: {exposed is List<string>}");
try
{
    ((IList<string>)view).Add("Intruder");
}
catch (NotSupportedException e)
{
    Console.WriteLine($"Add:       {e.Message}");
}

class Course
{
    private readonly List<string> students = [];

    public Course(string name)
    {
        Name = name;
        Students = students.AsReadOnly();                   // created once, reused by every caller
    }

    public string Name { get; }
    public ReadOnlyCollection<string> Students { get; }

    public void Enroll(string student) => students.Add(student);
    public bool Drop(string student) => students.Remove(student);
    public ImmutableArray<string> Snapshot() => [.. students];
}
