// Listing 3.14: comments of every kind
/*
   This program converts a temperature from Celsius to Fahrenheit.
   It is a demonstration of comments, so it has far too many of them.
*/
double celsius = 20;                 // the value to convert
double fahrenheit = ToFahrenheit(celsius);
Console.WriteLine($"{celsius} °C = {fahrenheit} °F");

// TODO: read the value from the keyboard (see section 3.7)

/// <summary>Converts a temperature from degrees Celsius to degrees Fahrenheit.</summary>
/// <param name="celsius">The temperature in degrees Celsius.</param>
/// <returns>The same temperature in degrees Fahrenheit.</returns>
static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
