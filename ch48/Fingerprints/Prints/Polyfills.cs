// What the compiler and our code expect, and .NET Standard 2.0 does not have.
#if NETSTANDARD
using System.Runtime.CompilerServices;

namespace System
{
    internal static class ArgumentExtensions
    {
        extension(ArgumentNullException)
        {
            public static void ThrowIfNull(object? argument, [CallerArgumentExpression(nameof(argument))] string? name = null)
            {
                if (argument is null)
                {
                    throw new ArgumentNullException(name);
                }
            }
        }
    }
}

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit;                // needed for init, and therefore for records

    [AttributeUsage(AttributeTargets.Parameter)]
    internal sealed class CallerArgumentExpressionAttribute(string parameterName) : Attribute
    {
        public string ParameterName { get; } = parameterName;
    }
}
#endif
