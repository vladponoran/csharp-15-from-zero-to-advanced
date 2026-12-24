// Listing 34.18: switch expressions that the compiler refuses or questions (build only)
int code = 3;
string? name = args.Length > 0 ? args[0] : null;

// The arms must have a common type, unless the context gives one
var mixed = code switch { 1 => "one", _ => 2 };
var noType = code switch { 1 => 1, _ => null };

// An arm that earlier arms already cover can never run
var shadowed = code switch { > 0 => "positive", 5 => "five", _ => "other" };
var discardFirst = code switch { _ => "any", 1 => "one" };

// Gaps: values that no arm handles, and null for a reference type
var gap = code switch { > 0 => 1, < 0 => -1 };
var noNull = name switch { "Ana" => 1, string => 2 };
var pairGap = (code, name) switch { (> 0, _) => 1, (_, null) => 2 };

// A switch expression is not a statement
code switch { 1 => Console.WriteLine("one"), _ => Console.WriteLine("other") };

// The switch statement has its own message for a section that cannot be reached
switch (code)
{
    case > 0:
        break;
    case 5:
        break;
}
