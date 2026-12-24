// Exercise 5.6 (solution): validate everything
bool valid = CheckName("") & CheckAge(200) & CheckEmail("ana.example.com");
Console.WriteLine($"valid with &:  {valid}");

valid = CheckName("") && CheckAge(200) && CheckEmail("ana.example.com");
Console.WriteLine($"valid with &&: {valid}");

static bool CheckName(string name)
{
    bool ok = name.Length > 0;
    if (!ok) Console.WriteLine("  error: the name is empty");
    return ok;
}

static bool CheckAge(int age)
{
    bool ok = age >= 0 && age <= 130;
    if (!ok) Console.WriteLine($"  error: {age} is not a valid age");
    return ok;
}

static bool CheckEmail(string email)
{
    bool ok = email.Contains('@');
    if (!ok) Console.WriteLine($"  error: \"{email}\" has no @");
    return ok;
}
