// Exercise 7.2 (solution): triangles
int[][] triangles = [[3, 3, 3], [3, 4, 4], [3, 4, 5], [1, 2, 3], [0, 1, 1]];

foreach (int[] t in triangles)
{
    int a = t[0], b = t[1], c = t[2];
    string result;
    if (a <= 0 || b <= 0 || c <= 0 || a >= b + c || b >= a + c || c >= a + b)
    {
        result = "not a triangle";
    }
    else if (a == b && b == c)
    {
        result = "equilateral";
    }
    else if (a == b || b == c || a == c)
    {
        result = "isosceles";
    }
    else
    {
        result = "scalene";
    }
    Console.WriteLine($"({a}, {b}, {c}): {result}");
}
