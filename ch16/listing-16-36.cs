// Listing 16.36: what the compiler refuses with exception classes
try
{
    throw new LoanProblem();                        // CS0029: LoanProblem does not convert to Exception
}
catch (LoanProblem) { }                             // CS0155: catch accepts only exceptions
catch (Exception) { }
catch (LibraryException) { }                        // CS0160: already caught by catch (Exception)

try
{
    Console.WriteLine("checking");
}
catch (LibraryException) { }
catch (ItemLostException) { }                       // CS0160: ItemLostException is a LibraryException

class LoanProblem { }                               // forgot ": Exception"
class LibraryException : Exception { }
class ItemLostException : LibraryException { }
