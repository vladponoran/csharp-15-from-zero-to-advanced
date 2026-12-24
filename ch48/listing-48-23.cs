// Listing 48.23: a combination that must never leave the house
#:property DefineConstants=$(DefineConstants);SANDBOX

#if SANDBOX && !DEBUG
#error The payments go to the test service (SANDBOX). Do not publish this build.
#endif

#if SANDBOX
const string Service = "https://payments.example/test";
#else
const string Service = "https://payments.example/live";
#endif

Console.WriteLine($"fines are paid at {Service}");
