// Listing 5.10: compound assignment, increment and decrement
int score = 10;
score += 5;
Console.WriteLine($"after += 5: {score}");
score -= 3;
Console.WriteLine($"after -= 3: {score}");
score *= 2;
Console.WriteLine($"after *= 2: {score}");
score /= 4;
Console.WriteLine($"after /= 4: {score}");
score %= 4;
Console.WriteLine($"after %= 4: {score}");

string message = "Hello";
message += ", world";
Console.WriteLine(message);

int i = 5;
int post = i++;
Console.WriteLine($"post = i++  -> post = {post}, i = {i}");
int pre = ++i;
Console.WriteLine($"pre = ++i   -> pre = {pre}, i = {i}");
int j = 5;
Console.WriteLine($"j-- prints {j--}, then j = {j}");
Console.WriteLine($"--j prints {--j}, then j = {j}");

byte small = 200;
small += 100;
Console.WriteLine($"byte 200 += 100 -> {small}");

string? nickname = null;
nickname ??= "guest";
Console.WriteLine($"nickname = {nickname}");
