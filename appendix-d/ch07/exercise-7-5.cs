// Exercise 7.5 (solution): shipping cost with a switch expression on a string key
Console.WriteLine(Shipping("RO", 1.5, 100));
Console.WriteLine(Shipping("RO", 3, 100));
Console.WriteLine(Shipping("RO", 3, 350));
Console.WriteLine(Shipping("EU", 1, 350));
Console.WriteLine(Shipping("EU", 5, 50));
Console.WriteLine(Shipping("US", 1, 500));

static int Shipping(string destination, double weight, decimal orderTotal) =>
    $"{destination}-{(weight > 2 ? "heavy" : "light")}" switch
    {
        _ when destination == "RO" && orderTotal > 300 => 0,
        "RO-light" => 15,
        "RO-heavy" => 25,
        "EU-light" => 40,
        "EU-heavy" => 70,
        _ => 120
    };
