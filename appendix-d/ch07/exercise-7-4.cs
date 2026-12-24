// Exercise 7.4 (solution): body mass index with a switch expression
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double[] weights = [50, 70, 85, 100, 70];
double[] heights = [1.75, 1.75, 1.75, 1.75, 0];
for (int i = 0; i < weights.Length; i++)
{
    double kg = weights[i];
    double m = heights[i];
    try
    {
        double bmi = kg / (m * m);
        Console.WriteLine($"{kg} kg, {m} m: BMI {bmi:F1}, {Category(bmi)}");
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine($"{kg} kg, {m} m: {e.Message}");
    }
}

static string Category(double bmi) => bmi switch
{
    double.NaN or <= 0 or double.PositiveInfinity =>
        throw new ArgumentOutOfRangeException(nameof(bmi), "The BMI must be a positive number."),
    < 18.5 => "underweight",
    < 25 => "normal",
    < 30 => "overweight",
    _ => "obese"
};
