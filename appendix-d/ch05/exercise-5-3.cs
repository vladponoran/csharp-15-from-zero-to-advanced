// Exercise 5.3 (solution): wrapping around a week
int day = 2; // Wednesday

int naiveForward = (day + 10) % 7;
int naiveBackward = (day - 10) % 7;
Console.WriteLine($"naive:   +10 -> {naiveForward}, -10 -> {naiveBackward}");

int forward = ((day + 10) % 7 + 7) % 7;
int backward = ((day - 10) % 7 + 7) % 7;
Console.WriteLine($"correct: +10 -> {forward}, -10 -> {backward}");
