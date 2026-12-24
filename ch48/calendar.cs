#!/usr/bin/env dotnet
// The library that listing 48.32 refers to
#:property OutputType=Library

namespace Calendar;

public static class Loans
{
    public static DateOnly Due(DateOnly today, int days) => today.AddDays(days);
}
