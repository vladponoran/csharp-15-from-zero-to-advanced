// Program.cs: the top-level statements
Ledger ledger = new Ledger();
ledger += new Fine("Ana", (CallNumber)"QA76 H47", 3);
ledger += new Fine("Ion", (CallNumber)"PR4034 E5", 30);
ledger += new Fine("ana", (CallNumber)"QA9 K56", 12);
ledger += new Fine("Mara", (CallNumber)"PS3563 O8", 7);
ledger += new Fine("Ion", (CallNumber)"QA76 C15", 1);

Console.WriteLine($"{ledger.Count} fines, total {ledger.Total}");
Console.WriteLine($"Ana owes {ledger["Ana"]}, Ion owes {ledger["ION"]}, Dan owes {ledger["Dan"]}");
Console.WriteLine($"the first fine: {ledger[0]}");

Console.WriteLine("\nin shelf order:");
foreach (Fine fine in ledger.Sorted(new ByShelfOrder())) Console.WriteLine($"  {fine}");
Console.WriteLine("largest first:");
foreach (Fine fine in ledger.Sorted(new ByAmountDescending())) Console.WriteLine($"  {fine}");

// a fine built separately is equal to the recorded one, so it can be removed
ledger -= new Fine("Ana", (CallNumber)"qa76  h47", 3);
Console.WriteLine($"\nafter a payment: {ledger.Count} fines, Ana owes {ledger["Ana"]}");

try
{
    ledger += new Fine("Mara", (CallNumber)"PS3563 O8", 7);
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

try
{
    CallNumber bad = (CallNumber)"76QA";
}
catch (FormatException e)
{
    Console.WriteLine(e.Message);
}

Money cap = Fine.Cap;
decimal plain = cap;                                  // implicit: exact
Money rounded = (Money)2.345m;                        // explicit: rounds
Console.WriteLine($"cap {cap} as decimal {plain}; (Money)2.345m = {rounded}");
Console.WriteLine($"QA9 K56 < QA76 H47: {(CallNumber)"QA9 K56" < (CallNumber)"QA76 H47"}, " +
                  $"as strings: {string.CompareOrdinal("QA9 K56", "QA76 H47") < 0}");
