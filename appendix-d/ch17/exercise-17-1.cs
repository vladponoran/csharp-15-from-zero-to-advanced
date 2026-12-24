// Exercise 17.1: Payroll with an abstract base class
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Employee[] staff =
[
    new SalariedEmployee("Ana Pop", 4200m),
    new HourlyEmployee("Dan Ionescu", 172, 25m),
    new Manager("Ioana Marin", 6000m),
];

decimal total = 0;
foreach (Employee employee in staff)
{
    Console.WriteLine(employee.PayslipLine());
    total += employee.MonthlyPay();
}
Console.WriteLine($"Total payroll: {total:N2}");

abstract class Employee
{
    protected Employee(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public string Name { get; }

    public abstract decimal MonthlyPay();

    public virtual string Title => "Employee";

    // Not virtual: every payslip line has the same layout
    public string PayslipLine() => $"{Name,-12} {Title,-16} {MonthlyPay(),10:N2}";
}

class SalariedEmployee : Employee
{
    public SalariedEmployee(string name, decimal salary) : base(name)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(salary);
        Salary = salary;
    }

    public decimal Salary { get; }

    public override decimal MonthlyPay() => Salary;
}

class HourlyEmployee : Employee
{
    private const int RegularHours = 160;

    public HourlyEmployee(string name, int hours, decimal rate) : base(name)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(hours);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rate);
        Hours = hours;
        Rate = rate;
    }

    public int Hours { get; }
    public decimal Rate { get; }

    public override string Title => "Hourly employee";

    public override decimal MonthlyPay()
    {
        int regular = Math.Min(Hours, RegularHours);
        int overtime = Hours - regular;
        return regular * Rate + overtime * Rate * 1.5m;
    }
}

class Manager : SalariedEmployee
{
    public Manager(string name, decimal salary) : base(name, salary) { }

    public sealed override string Title => "Manager";

    // base.MonthlyPay() is SalariedEmployee.MonthlyPay: the salary
    public sealed override decimal MonthlyPay() => base.MonthlyPay() * 1.10m;
}

// class SeniorManager : Manager
// {
//     public override decimal MonthlyPay() => 0;
//     // error CS0239: 'SeniorManager.MonthlyPay()': cannot override inherited member
//     // 'Manager.MonthlyPay()' because it is sealed
// }
