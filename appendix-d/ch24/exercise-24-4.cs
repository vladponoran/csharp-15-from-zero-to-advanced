// Exercise 24.4: converters that can be chained
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

IConverter<string, int> parse = new TextToNumber();
IConverter<int, double> toKilometres = new MilesToKilometres();
IConverter<double, string> label = new DistanceLabel();

var milesToLabel = new Chain<string, int, double>(parse, toKilometres);
var whole = new Chain<string, double, string>(milesToLabel, label);

string[] inputs = ["26", "100", "3"];
foreach (string input in inputs)
{
    Console.WriteLine($"{input,4} miles -> {whole.Convert(input)}");
}

Console.WriteLine(Describe(whole));

static string Describe<TIn, TOut>(IConverter<TIn, TOut> converter) =>
    $"{converter.GetType().Name}: {typeof(TIn).Name} -> {typeof(TOut).Name}";

interface IConverter<TIn, TOut>
{
    TOut Convert(TIn input);
}

class TextToNumber : IConverter<string, int>
{
    public int Convert(string input) => int.Parse(input);
}

class MilesToKilometres : IConverter<int, double>
{
    public double Convert(int input) => input * 1.609344;
}

class DistanceLabel : IConverter<double, string>
{
    public string Convert(double input) => $"{input:F1} km";
}

class Chain<TA, TB, TC> : IConverter<TA, TC>
{
    private readonly IConverter<TA, TB> first;
    private readonly IConverter<TB, TC> second;

    public Chain(IConverter<TA, TB> first, IConverter<TB, TC> second)
    {
        this.first = first;
        this.second = second;
    }

    public TC Convert(TA input) => second.Convert(first.Convert(input));
}
