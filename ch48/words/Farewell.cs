static class Farewell
{
#if FORMAL
    public const string Text = "Yours sincerely";
#else
    public const string Text = "See you";
#endif
}
