// Listing 13.20: defensive copies of arrays, on the way in and on the way out
int[] marks = [9, 7, 10];

LeakyCourse leaky = new LeakyCourse("Math", marks);
marks[0] = 1;                                       // the caller changes its own array...
int[] fromLeaky = leaky.GetMarks();
fromLeaky[1] = 2;                                   // ...and the array that the getter returned
Console.WriteLine($"leaky: {leaky.Describe()}");    // both changes reached the private state

marks = [9, 7, 10];
SafeCourse safe = new SafeCourse("Math", marks);
marks[0] = 1;
int[] fromSafe = safe.GetMarks();
fromSafe[1] = 2;
Console.WriteLine($"safe:  {safe.Describe()}");     // the object is unaffected
Console.WriteLine($"safe, one mark at a time: {safe.GetMark(0)}, count {safe.GetCount()}");
Console.WriteLine($"two calls, two copies: {!object.ReferenceEquals(safe.GetMarks(), safe.GetMarks())}");

class LeakyCourse
{
    private readonly string name;
    private readonly int[] marks;

    public LeakyCourse(string name, int[] marks)
    {
        this.name = name;
        this.marks = marks;                         // stores the caller's array: shared from now on
    }

    public int[] GetMarks() => marks;               // hands out the private array itself

    public string Describe() => $"{name} [{string.Join(", ", marks)}]";
}

class SafeCourse
{
    private readonly string name;
    private readonly int[] marks;

    public SafeCourse(string name, int[] marks)
    {
        int[] copy = [.. marks];                    // copy first...
        foreach (int mark in copy)                  // ...then validate the copy, which nobody else has
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(mark, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(mark, 10);
        }
        this.name = name;
        this.marks = copy;
    }

    public int[] GetMarks() => [.. marks];          // a new copy for every caller

    public int GetMark(int index) => marks[index];  // no copy needed: an int is a value

    public int GetCount() => marks.Length;

    public string Describe() => $"{name} [{string.Join(", ", marks)}]";
}
