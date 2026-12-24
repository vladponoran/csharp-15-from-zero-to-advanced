// Listing 13.2: objects instead of parallel arrays, and the default values of fields
Student[] students = new Student[3];                // an array of three references, all null
Console.WriteLine($"students[0] is null: {students[0] is null}");

string[] names = ["Ana", "Bogdan", "Carmen"];
int[] scores = [87, 92, 78];
for (int i = 0; i < students.Length; i++)
{
    students[i] = new Student();                    // each element needs its own object
    students[i].Name = names[i];
    students[i].Score = scores[i];
    students[i].Passed = scores[i] >= 80;
}

Student best = students[0];
foreach (Student s in students)
{
    if (s.Score > best.Score)
    {
        best = s;
    }
}
Console.WriteLine($"best: {best.Name} with {best.Score}, passed: {best.Passed}");

Student empty = new Student();
Console.WriteLine($"defaults: Name is null: {empty.Name is null}, Score = {empty.Score}, Passed = {empty.Passed}");

Student[] later = new Student[2];
try
{
    later[0].Score = 50;                            // no object yet: the element is null
}
catch (NullReferenceException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

class Student
{
    public string? Name;                            // reference type field: null by default
    public int Score;                               // 0
    public bool Passed;                             // false
}
