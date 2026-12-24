#if NETSTANDARD
using System.Runtime.CompilerServices;

namespace System
{
    internal static class MissingMembers
    {
        extension(string text)
        {
            public bool Contains(string value, StringComparison comparison) => text.IndexOf(value, comparison) >= 0;

            public string[] Split(char separator, StringSplitOptions options) => text.Split([separator], options);
        }

        extension(Math)
        {
            public static int Clamp(int value, int min, int max) => Math.Min(Math.Max(value, min), max);
        }

        extension(ArgumentOutOfRangeException)
        {
            public static void ThrowIfNegative(int value, [CallerArgumentExpression(nameof(value))] string? name = null)
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(name, value, "must not be negative");
                }
            }
        }
    }
}

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit;

    [AttributeUsage(AttributeTargets.Parameter)]
    internal sealed class CallerArgumentExpressionAttribute(string parameterName) : Attribute
    {
        public string ParameterName { get; } = parameterName;
    }
}
#endif
