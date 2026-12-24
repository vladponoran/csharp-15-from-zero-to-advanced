// Listing 19.24: operators on enums
Stage stage = Stage.Draft;
stage++;                                      // the next value: Review
Console.WriteLine($"after ++: {stage}");
stage += 2;                                   // enum + int gives an enum
Console.WriteLine($"after += 2: {stage}");
stage++;                                      // past the last name: no error
Console.WriteLine($"after ++ again: {stage}");

int distance = Stage.Published - Stage.Draft; // enum - enum gives the underlying type
Console.WriteLine($"Published - Draft = {distance}");
Console.WriteLine($"Review < Approved: {Stage.Review < Stage.Approved}, CompareTo: {Stage.Published.CompareTo(Stage.Draft)}");

for (Stage s = Stage.Draft; s <= Stage.Published; s++)
{
    Console.Write($"{s} ");
}
Console.WriteLine();

Stage mask = Stage.Review | Stage.Approved;   // bitwise operators work on every enum
Console.WriteLine($"Review | Approved = {mask} ({(int)mask})");

object boxed = Stage.Approved;
int asInt = (int)boxed;                       // a boxed enum unboxes as its underlying type
object boxedInt = 1;
Stage asStage = (Stage)boxedInt;              // ... and the other way round
Console.WriteLine($"unboxed as int: {asInt}, int unboxed as Stage: {asStage}");
Console.WriteLine($"Equals(object): {Stage.Approved.Equals(2)}, {Stage.Approved.Equals((Stage)2)}");

enum Stage
{
    Draft,
    Review,
    Approved,
    Published
}
