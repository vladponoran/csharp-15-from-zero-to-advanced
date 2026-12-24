// Exercise 32.3: joining students, courses and enrollments
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Student[] students = [new(1, "Ana"), new(2, "Ion"), new(3, "Maria"), new(4, "Dan")];
Course[] courses = [new("CS101", "Programming"), new("MA201", "Algebra"), new("HI110", "History"), new("PH150", "Physics")];
Enrollment[] enrollments =
[
    new(1, "CS101", 9), new(1, "MA201", 7), new(2, "CS101", 6),
    new(3, "HI110", 10), new(3, "CS101", 8), new(3, "MA201", 9), new(5, "CS101", 4),
];

// (a) A three-way inner join in query syntax: two join clauses
var report =
    from e in enrollments
    join s in students on e.StudentId equals s.Id
    join c in courses on e.Code equals c.Code
    orderby s.Name, c.Title
    select $"{s.Name} {c.Title} {e.Grade}";
Console.WriteLine($"(a) {string.Join("; ", report)}");

// (b) Every student, with the number of courses and the average grade: a group join
var cards =
    from s in students
    join e in enrollments on s.Id equals e.StudentId into theirs
    select $"{s.Name}: courses {theirs.Count()}, average {theirs.Average(e => (double?)e.Grade)?.ToString("0.00") ?? "-"}";
Console.WriteLine($"(b) {string.Join("; ", cards)}");

// (c) The courses nobody took, in two ways: a left join with no match, and ExceptBy
var emptyLeft = courses.LeftJoin(enrollments, c => c.Code, e => e.Code)
                       .Where(p => p.Item2 is null)
                       .Select(p => p.Item1.Title);
var emptyExcept = courses.ExceptBy(enrollments.Select(e => e.Code), c => c.Code).Select(c => c.Title);
Console.WriteLine($"(c) LeftJoin: {string.Join(", ", emptyLeft)}; ExceptBy: {string.Join(", ", emptyExcept)}");

// (d) Two gradebooks fully joined: who improved, who is new, who left
(string Name, int Grade)[] first = [("Ana", 7), ("Ion", 5), ("Maria", 9)];
(string Name, int Grade)[] second = [("Maria", 10), ("Ana", 6), ("Dan", 8)];
var changes = first.FullJoin(second, f => f.Name, s => s.Name, (f, s) =>
    f.Name is null ? $"{s.Name}: new, {s.Grade}"
    : s.Name is null ? $"{f.Name}: left after {f.Grade}"
    : $"{f.Name}: {f.Grade} -> {s.Grade} ({s.Grade - f.Grade:+0;-0;0})");
Console.WriteLine($"(d) {string.Join("; ", changes)}");

record Student(int Id, string Name);
record Course(string Code, string Title);
record Enrollment(int StudentId, string Code, int Grade);
