// Listing 14.23: nested initializers on arrays and on several levels
Gradebook book = new Gradebook
{
    Student = "Ana",
    Scores = { [0] = 9, [2] = 7 },                  // sets elements of the existing array
    Teacher = { Name = "Ion", Office = { Room = "B12" } },   // two levels deep, no new objects
};
Console.WriteLine(book.Describe());

try
{
    Gradebook wrong = new Gradebook { Student = "Bogdan", Scores = { [5] = 10 } };
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("Scores = { [5] = 10 }: IndexOutOfRangeException, the array has 3 elements");
}

class Office
{
    public string Room { get; set; } = "";
}

class Teacher
{
    public string Name { get; set; } = "";
    public Office Office { get; } = new Office();
}

class Gradebook
{
    public string Student { get; set; } = "";
    public int[] Scores { get; } = new int[3];
    public Teacher Teacher { get; } = new Teacher();

    public string Describe() =>
        $"{Student}: [{string.Join(", ", Scores)}], teacher {Teacher.Name}, room {Teacher.Office.Room}";
}
