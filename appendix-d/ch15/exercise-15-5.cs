// Exercise 15.5: two classes called Report, in two namespaces
using DailyReport = Weather.Daily.Report;
using MonthlyReport = Weather.Monthly.Report;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double[] week = [21.5, 23.0, 19.5, 24.5, 22.0];
DailyReport today = new DailyReport(week[^1]);
MonthlyReport month = new MonthlyReport(week);
Console.WriteLine(today.Describe());
Console.WriteLine(month.Describe());
Console.WriteLine($"{typeof(DailyReport).FullName} and {typeof(MonthlyReport).FullName}");

namespace Weather.Units
{
    static class Temperature
    {
        public static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
    }
}

namespace Weather.Daily
{
    using Weather.Units;

    class Report(double celsius)
    {
        public string Describe() => $"today: {celsius:F1} C ({Temperature.ToFahrenheit(celsius):F1} F)";
    }
}

namespace Weather.Monthly
{
    using Weather.Units;

    class Report(double[] values)
    {
        public string Describe()
        {
            double sum = 0;
            foreach (double value in values)
            {
                sum += value;
            }
            double average = sum / values.Length;
            return $"average of {values.Length} days: {average:F1} C ({Temperature.ToFahrenheit(average):F1} F)";
        }
    }
}
