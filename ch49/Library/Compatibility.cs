// The types that .NET 10 lacks and this project needs. When .NET 10 is no longer a target, delete this file and OlderLinq.cs.
#if !NET10_0_OR_GREATER
#error The library needs .NET 10 or later.
#endif

#if !NET11_0_OR_GREATER
namespace System.Runtime.CompilerServices
{
    // The compiler looks for these three when it translates union and closed.
    internal interface IUnion
    {
        object? Value { get; }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
    internal sealed class UnionAttribute : Attribute;

    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    internal sealed class IsClosedTypeAttribute : Attribute
    {
        public Type[] DerivedTypes { get; set; } = [];
    }
}
#endif
