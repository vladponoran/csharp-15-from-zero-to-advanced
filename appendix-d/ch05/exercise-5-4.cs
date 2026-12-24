// Exercise 5.4 (solution): style flags
const int Bold = 1, Italic = 2, Underline = 4;

int style = 0;
style |= Bold | Underline;
Console.WriteLine($"style = {style:B3}");
Console.WriteLine($"italic: {(style & Italic) != 0}");

style ^= Underline;
Console.WriteLine($"after toggling underline: {style:B3}");
style ^= Underline;
Console.WriteLine($"after toggling it again:  {style:B3}");
