#define FORMAL                                          // valid in this file only
#:property DefineConstants=$(DefineConstants);WITH_GREETING

static class Greeting
{
#if FORMAL
    public const string Text = "Dear reader";
#else
    public const string Text = "Hi";
#endif
}
