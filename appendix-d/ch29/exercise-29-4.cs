// Exercise 29.4: validators combined in one multicast delegate, every result collected
Validator<Member> rules = NameNotEmpty;
rules += AgeInRange;
rules += member => member.Email.Contains('@') ? null : "the email has no @";

Member[] members = [new("Ana", 34, "ana@example.org"), new("", 12, "nobody"), new("Ion", 130, "ion@example.org")];
foreach (Member member in members)
{
    Console.WriteLine($"{member}: last result only: {rules(member) ?? "ok"}");
    List<string> problems = Validation.All(rules, member);
    Console.WriteLine($"  all results: {(problems.Count == 0 ? "ok" : string.Join("; ", problems))}");
}

static string? NameNotEmpty(Member member) => string.IsNullOrWhiteSpace(member.Name) ? "the name is empty" : null;
static string? AgeInRange(Member member) => member.Age is >= 14 and <= 120 ? null : $"the age {member.Age} is out of range";

delegate string? Validator<in T>(T item);

record Member(string Name, int Age, string Email);

static class Validation
{
    public static List<string> All<T>(Validator<T> rules, T item)
    {
        List<string> problems = [];
        foreach (Validator<T> rule in rules.GetInvocationList())
        {
            if (rule(item) is string problem)
            {
                problems.Add(problem);
            }
        }
        return problems;
    }
}
