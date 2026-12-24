// Listing 10.7: the Array class: searching, sorting, filling
int[] numbers = [42, 7, 19, 3, 25, 7];

Console.WriteLine($"IndexOf(7) = {Array.IndexOf(numbers, 7)}, LastIndexOf(7) = {Array.LastIndexOf(numbers, 7)}, IndexOf(8) = {Array.IndexOf(numbers, 8)}");

Array.Sort(numbers);                                // sorts in place
Console.WriteLine($"sorted:   {string.Join(", ", numbers)}");
Array.Reverse(numbers);                             // reverses in place
Console.WriteLine($"reversed: {string.Join(", ", numbers)}");
Array.Sort(numbers);

int found = Array.BinarySearch(numbers, 19);
int missing = Array.BinarySearch(numbers, 20);
Console.WriteLine($"BinarySearch(19) = {found}, BinarySearch(20) = {missing}, ~{missing} = {~missing}");

string[] words = ["pear", "Apple", "fig", "banana", "Cherry"];
Array.Sort(words, StringComparer.Ordinal);
Console.WriteLine($"Ordinal:           {string.Join(", ", words)}");
Array.Sort(words, StringComparer.OrdinalIgnoreCase);
Console.WriteLine($"OrdinalIgnoreCase: {string.Join(", ", words)}");

string[] names = ["Carmen", "Ana", "Bogdan"];
int[] ages = [41, 29, 35];
Array.Sort(ages, names);                            // sorts ages, moves names along
Console.WriteLine($"by age: {names[0]} {ages[0]}, {names[1]} {ages[1]}, {names[2]} {ages[2]}");

int[] part = [9, 8, 7, 6, 5, 4];
Array.Sort(part, 1, 3);                             // only the 3 elements starting at index 1
Console.WriteLine($"Sort(part, 1, 3): {string.Join(", ", part)}");

int[] marks = [4, 9, 4, 1, 4, 9];
Console.WriteLine($"IndexOf(4, 1) = {Array.IndexOf(marks, 4, 1)}, IndexOf(4, 1, 1) = {Array.IndexOf(marks, 4, 1, 1)}");
Console.WriteLine($"LastIndexOf(9, 3) = {Array.LastIndexOf(marks, 9, 3)}, LastIndexOf(4, 3, 2) = {Array.LastIndexOf(marks, 4, 3, 2)}");

int[] filled = new int[6];
Array.Fill(filled, -1);
Array.Clear(filled, 1, 2);                          // back to the default value
Console.WriteLine($"Fill then Clear(1, 2): {string.Join(", ", filled)}");
Array.Fill(filled, 7, 3, 2);                        // the value 7 in 2 elements from index 3
Console.WriteLine($"Fill(7, 3, 2):         {string.Join(", ", filled)}");
Array.Clear(filled);                                // the whole array
Console.WriteLine($"Clear():               {string.Join(", ", filled)}");
