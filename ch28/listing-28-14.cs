// Listing 28.14: what the compiler refuses in iterators (build only)
Console.WriteLine("This program does not compile.");

static class Refused
{
    static List<int> AsList()                          // CS1624: List<int> is not an iterator interface type
    {
        yield return 1;
    }

    static IEnumerable<int> WithValue()
    {
        return [1, 2];                                 // fine: no yield, so this is an ordinary method
    }

    static IEnumerable<int> Both()
    {
        yield return 1;
        return [2];                                    // CS1622: an iterator cannot return a value
    }

    static IEnumerable<int> PlainReturn()
    {
        yield return 1;
        return;                                        // CS1622 as well: write yield break
    }

    static IEnumerable<int> ByRef(ref int start)       // CS1623: no ref, in or out parameters
    {
        yield return start;
    }

    static IEnumerable<int> InTryCatch()
    {
        try
        {
            yield return 1;                            // CS1626: not in a try block that has a catch
        }
        catch (InvalidOperationException)
        {
            yield return -1;                           // CS1631: not in a catch block
        }
    }

    static IEnumerable<int> InFinally()
    {
        try
        {
            yield return 1;                            // allowed: this try block has only a finally
        }
        finally
        {
            yield break;                               // CS1625: no yield at all in a finally block
        }
    }

    static IEnumerable<int> BreakInTryCatch()
    {
        try
        {
            yield break;                               // allowed: yield break may appear in try with catch
        }
        catch (InvalidOperationException)
        {
            yield break;                               // allowed in catch too
        }
    }
}
