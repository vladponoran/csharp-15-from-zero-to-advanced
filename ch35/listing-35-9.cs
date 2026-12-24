// Listing 35.9: null, the discard and the null state (build only)
#pragma warning disable CS8321                         // the functions are compiled, not called

static string A(Shape s) => s switch                   // no diagnostic: _ still catches a null
{
    Circle => "circle",
    Square => "square",
    _ => "?",
};
static string B(Shape s) => s switch
{
    Circle => "circle",
    Square => "square",
    Shape => "?",                                      // CS8510: a Shape pattern never matches null
};
static string C(Shape? s) => s switch
{
    Circle => "circle",
    Square => "square",
    null => "none",
    _ => "?",                                          // CS8510: nothing is left
};
static string D(bool flag) => flag switch
{
    true => "yes",
    false => "no",
    _ => "?",                                          // CS8510: a bool is never null
};
static bool E(Shape s) => s is Circle or Square;       // no warning: false for null

// Unions: the null state of Value decides, in a tuple as well as alone
static string F(Pet pet) => pet switch                 // no warning: Cat and Dog are not nullable
{
    Cat => "cat",
    Dog => "dog",
};
static string G((Pet, int) pair) => pair switch        // no warning, for the same reason
{
    (Cat, _) => "cat",
    (Dog, _) => "dog",
};
static string H(Owner owner) => owner switch           // CS8655: string? may be null
{
    string => "name",
    int => "number",
};
static string I((Owner, int) pair) => pair switch      // CS8655, with the example (null, _)
{
    (string, _) => "name",
    (int, _) => "number",
};
static string J(Pet pet)
{
    if (pet is null)                                   // after this test, null is possible
    {
        return "empty";
    }
    return pet switch { Cat => "cat", Dog => "dog" };  // no warning: this branch knows it is not null
}

#nullable disable
static string K(Shape s) => s switch                   // no warning: where nullable is disabled, null is not tracked
{
    Circle => "circle",
    Square => "square",
};
#nullable restore

closed record Shape;
sealed record Circle : Shape;
sealed record Square : Shape;
union Pet(Cat, Dog);
union Owner(string?, int);
record Cat;
record Dog;
