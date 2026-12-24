namespace Unsupported;

public interface IRules
{
    static double Half(double value) => value / 2;              // fine: non-virtual static

    string Name { get; }

    string Describe() => $"rules for {Name}";                   // an instance body
    private string Prefix() => "rule: ";                        // a private instance body
    sealed string Title() => Prefix() + Name;                   // a sealed instance body
    protected int Version { get; }                              // protected
    static abstract IRules Create();                            // static abstract
    static virtual string Kind => "general";                    // static virtual
}
