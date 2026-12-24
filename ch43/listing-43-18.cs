// Listing 43.18: what the compiler finds, and what it does not find (does not compile)
DateOnly lent = new(2027, 1, 11), due = new(2027, 2, 1);
DateTime now = new(2027, 1, 20, 9, 0, 0);

DateOnly today = now;                                              // 1: the time would be lost
bool late = now > due;                                             // 2: a day and a time cannot be compared
TimeSpan days = due - lent;                                        // 3: DateOnly has no subtraction
DateTime nonsense = now + now;                                     // 4: a moment plus a moment
TimeSpan area = TimeSpan.FromHours(2) * TimeSpan.FromHours(3);     // 5: hours times hours
DateTime tomorrow = now + 1;                                       // 6: one what?

now.AddDays(1);                                                    // the result is lost, and nobody objects
DateOnly impossible = new(2027, 2, 30);                            // an exception at run time

static void Wait(TimeSpan limit = TimeSpan.FromSeconds(5)) { }     // 7: not a constant
