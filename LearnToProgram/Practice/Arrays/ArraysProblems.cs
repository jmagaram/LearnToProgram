using LearnToProgram.Practice.Writing;

namespace LearnToProgram.Practice.Arrays;

// The Arrays 2 problems: first without loops, then with loops. The tests for each problem are in
// ArraysSource.Harness, under the same Id. TestCount must match the number of tests there.
public static class ArraysProblems
{
    const string SumExample = """
        int total = 0;
        for (int i = 0; i < a.Length; i = i + 1)
        {
            total = total + a[i];
        }
        return total;
        """;

    const string Todo0 = "// TODO\nreturn 0;";
    const string TodoFalse = "// TODO\nreturn false;";
    const string Todo = "// TODO";

    public static readonly WriteProblem[] All =
    {
        // ---------- No loops ----------
        new("1", "The first number in a. The array is never empty.",
            "int", "GetFirst", "int[] a", Todo0, 4),
        new("2", "The last number in a. Use a.Length. The array is never empty.",
            "int", "GetLast", "int[] a", Todo0, 5),
        new("3", "The first number plus the last number. The array is never empty.",
            "int", "SumOfEnds", "int[] a", Todo0, 5),
        new("4", "Swap the first and the last number in a. The array is never empty.",
            "void", "SwapFirstAndLast", "int[] a", Todo, 5),
        new("5", "start has 3 numbers. Put the same 3 numbers into sorted, from small to large. " +
                 "Use only if and else (no loops). Don't change start.",
            "void", "Sort3", "int[] start, int[] sorted", Todo, 8),
        new("6", "Challenge: a has 3 numbers. Sort a itself from small to large, by swapping its numbers. " +
                 "Use only if and else.",
            "void", "Sort3InPlace", "int[] a", Todo, 8),

        // ---------- With loops ----------
        new("7", "The sum of all the numbers in a. This one is already done, as an example.",
            "int", "Sum", "int[] a", SumExample, 5, IsExample: true),
        new("8", "How many numbers in a are bigger than limit?",
            "int", "CountAbove", "int[] a, int limit", Todo0, 6),
        new("9", "The largest number in a. The array is never empty.",
            "int", "Max", "int[] a", Todo0, 6),
        new("10", "true if every number is bigger than the one before it. " +
                  "An empty array and an array with one number count as increasing.",
            "bool", "IsIncreasing", "int[] a", TodoFalse, 8),
        new("11", "result has the same length as a. Fill result with a's numbers in reverse order. Don't change a.",
            "void", "ReverseInto", "int[] a, int[] result", Todo, 5),
        new("12", "Challenge: reverse a itself, by swapping its numbers. Don't create a new array.",
            "void", "ReverseInPlace", "int[] a", Todo, 5),
        new("13", "true if words reads the same from both ends, like {\"up\", \"down\", \"up\"}.",
            "bool", "IsPalindrome", "string[] words", TodoFalse, 7),
        new("14", "true if every number, from the third one on, is the sum of the two before it, " +
                  "like {1, 1, 2, 3, 5, 8}. An array with fewer than 3 numbers counts as true.",
            "bool", "IsFibonacciLike", "int[] a", TodoFalse, 8),
    };

    public static readonly WriteCourse Course = new("Arrays", All, ArraysSource.Header, ArraysSource.Harness, HintFor, TipsFor);

    // Tips for array compiler errors. HarnessRunner's tips are used for everything else.
    static string? HintFor(string id, string message) => id switch
    {
        "CS1955" when message.Contains("Length") =>
            "Length has no ( ). Write a.Length, not a.Length().",
        "CS1061" when message.Contains("'length'") =>
            "Length starts with a capital L: a.Length",
        "CS1061" or "CS0117" when message.Contains("'Count'") || message.Contains("'Size'") =>
            "The number of items in an array is a.Length",
        "CS0022" =>
            "A normal array needs one index: a[i]. Two indexes, like grid[row, col], are for 2D arrays.",
        "CS0029" or "CS0266" when message.Contains("'int[]' to 'int'") =>
            "This is the whole array. Use a[i] to get one number from it.",
        "CS0019" when message.Contains("'int[]'") =>
            "One side is the whole array. Use a[i] to get one number from it.",
        "CS1012" or "CS0019" when message.Contains("character literal") || message.Contains("'char'") =>
            "Strings use double quotes, like \"red\". Single quotes ('r') are for a single char.",
        "CS0029" when message.Contains("'char' to 'string'") =>
            "Strings use double quotes, like \"red\". Single quotes ('r') are for a single char.",
        "CS0103" => "C# cares about upper and lower case, and only knows names that exist in this method " +
                    "(like its parameters) or that you created with a variable.",
        _ => null,
    };

    // Plain-language tips for the ways array code usually goes wrong.
    static IEnumerable<string> TipsFor(WriteResult r)
    {
        var got = r.Rows.Where(x => !x.Ok).Select(x => x.Got).ToList();
        if (got.Any(g => g.Contains("IndexOutOfRangeException")))
            yield return "Your code used an index outside the array. The indexes go from 0 to a.Length - 1.";
        if (got.Any(g => g.StartsWith("never ends: a loop")))
            yield return "A loop never stopped. Check that the loop variable changes each time, like i = i + 1.";
        if (got.Any(g => g.StartsWith("never ends: a method")))
            yield return "Your method keeps calling itself. Make sure it stops.";
        if (got.Any(g => g.StartsWith("changed ")))
            yield return "Your code changed an array it was told not to change. Only write into the other array.";
        if (got.Any(g => g.Contains("NotImplementedException")))
            yield return "This calls one of your other methods that isn't done yet or doesn't compile.";
    }
}
