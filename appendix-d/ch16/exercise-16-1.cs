// Exercise 16.1: a hierarchy of employees
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Employee[] staff =
[
    new Manager("Ana", 6000m, 4),
    new Developer("Bogdan", 4500m),
    new Intern("Carmen", 1200m),
];

foreach (Employee employee in staff)
{
    Console.WriteLine($"{employee}, annual cost {employee.AnnualCost():F2}");
    if (employee is Manager manager)
    {
        Console.WriteLine($"  manages {manager.TeamSize} people, with bonus {manager.AnnualCostWithBonus():F2}");
    }
}

try
{
    Developer wrong = new Developer("Dan", -100m);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

class Employee
{
    protected Employee(string name, decimal salary)
    {
        Name = CheckName(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(salary);
        Salary = salary;
    }

    public string Name { get; }
    public decimal Salary { get; }

    public decimal AnnualCost() => 12 * Salary;

    public override string ToString() => $"{Name} ({GetType().Name}), {Salary:F2} per month";

    private static string CheckName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}

class Developer : Employee
{
    public Developer(string name, decimal salary) : base(name, salary) { }
}

class Manager : Employee
{
    public Manager(string name, decimal salary, int teamSize) : base(name, salary)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(teamSize);
        TeamSize = teamSize;
    }

    public int TeamSize { get; }

    public decimal AnnualCostWithBonus() => AnnualCost() + 500m * TeamSize;

    public override string ToString() => $"{base.ToString()}, team of {TeamSize}";
}

class Intern : Employee
{
    public Intern(string name, decimal stipend) : base(name, stipend) { }

    public override string ToString() => $"{Name} (intern), stipend {Salary:F2}";
}
