using LearnToProgram.Practice.Writing;

namespace LearnToProgram.Practice.Grids;

// The "Write the code" pages of the 2D Arrays area. The tests for each problem are in GridsSource, under
// the course's harness and the same Id. TestCount must match the number of tests there.
//   Whole: loops over every cell of a grid of any size (2D Arrays 2).
//   Lines: rows, columns and diagonals, like Bagrut questions (2D Arrays 3).
//   Board: tic-tac-toe on a 3 by 3 board of strings (2D Arrays 4).
public static class GridsProblems
{
    const string Todo0 = "// TODO\nreturn 0;";
    const string TodoFalse = "// TODO\nreturn false;";

    const string SumExample = """
        int total = 0;
        for (int row = 0; row < grid.GetLength(0); row = row + 1)
        {
            for (int col = 0; col < grid.GetLength(1); col = col + 1)
            {
                total = total + grid[row, col];
            }
        }
        return total;
        """;

    // ---------- 2D Arrays 2: the whole grid ----------

    public static readonly WriteProblem[] Whole =
    {
        new("1", "grid is 3 by 3. Return the number in the middle. No loops needed.",
            "int", "GetCenter", "int[,] grid", Todo0, 3),
        new("2", "The number in the bottom-right corner. The grid can be any size, so use GetLength. No loops needed.",
            "int", "BottomRight", "int[,] grid", Todo0, 4),
        new("3", "The sum of all the numbers in the grid. This one is already done, as an example: " +
                 "the outer loop goes over the rows, and the inner loop over the columns.",
            "int", "Sum", "int[,] grid", SumExample, 4, IsExample: true),
        new("4", "How many numbers in the grid are bigger than limit?",
            "int", "CountAbove", "int[,] grid, int limit", Todo0, 5),
        new("5", "The largest number in the grid. The grid is never empty.",
            "int", "Max", "int[,] grid", Todo0, 5),
        new("6", "true if x is somewhere in the grid.",
            "bool", "Contains", "int[,] grid, int x", TodoFalse, 5),
    };

    public static readonly WriteCourse WholeCourse =
        new("2D Arrays 2", Whole, GridsSource.Header, GridsSource.WholeHarness, HintFor, TipsFor);

    // ---------- 2D Arrays 3: rows, columns and diagonals ----------

    public static readonly WriteProblem[] Lines =
    {
        new("1", "The sum of the numbers in one row of the grid.",
            "int", "RowSum", "int[,] grid, int row", Todo0, 5),
        new("2", "The sum of the numbers in one column of the grid.",
            "int", "ColSum", "int[,] grid, int col", Todo0, 5),
        new("3", "grid is square (as many rows as columns). The sum of the main diagonal: " +
                 "from the top-left corner to the bottom-right corner, the cells where row == col.",
            "int", "MainDiagonalSum", "int[,] grid", Todo0, 4),
        new("4", "grid is square. The sum of the second diagonal: from the top-right corner to the bottom-left corner. " +
                 "In row r, the cell is in column n - 1 - r, where n is the number of rows.",
            "int", "SecondDiagonalSum", "int[,] grid", Todo0, 4),
        new("5", "grid is square. true if it is symmetric: every grid[row, col] equals grid[col, row], " +
                 "as if the main diagonal were a mirror.",
            "bool", "IsSymmetric", "int[,] grid", TodoFalse, 6),
        new("6", "Challenge: grid is square. true if it is a magic square: every row, every column and both diagonals " +
                 "have the same sum. You can call your other methods.",
            "bool", "IsMagicSquare", "int[,] grid", TodoFalse, 8),
    };

    public static readonly WriteCourse LinesCourse =
        new("2D Arrays 3", Lines, GridsSource.Header, GridsSource.LinesHarness, HintFor, TipsFor);

    // ---------- 2D Arrays 4: tic-tac-toe ----------

    public static readonly WriteProblem[] Board =
    {
        new("1", "A tic-tac-toe board is 3 by 3. Each square holds \"X\", \"O\" or \"\" (empty, shown as . in the tests). " +
                 "true if player (\"X\" or \"O\") has all three squares of the top row.",
            "bool", "TopRowWins", "string[,] board, string player", TodoFalse, 6),
        new("2", "true if player has all three squares of either diagonal: " +
                 "top-left to bottom-right, or top-right to bottom-left.",
            "bool", "DiagonalWins", "string[,] board, string player", TodoFalse, 7),
        new("3", "true if player has a whole row, a whole column or a whole diagonal of the board. " +
                 "You can use loops, or call your other methods.",
            "bool", "Wins", "string[,] board, string player", TodoFalse, 10),
    };

    public static readonly WriteCourse BoardCourse =
        new("2D Arrays 4", Board, GridsSource.Header, GridsSource.BoardHarness, HintFor, TipsFor);

    // Tips for 2D array compiler errors. HarnessRunner's tips are used for everything else.
    static string? HintFor(string id, string message) => id switch
    {
        "CS0022" =>
            "A 2D array needs two indexes in one pair of brackets: grid[row, col].",
        "CS1955" when message.Contains("GetLength") =>
            "GetLength needs ( ) and a number: grid.GetLength(0) for the rows, grid.GetLength(1) for the columns.",
        "CS0428" when message.Contains("GetLength") =>
            "GetLength needs a number in the ( ): grid.GetLength(0) for the rows, grid.GetLength(1) for the columns.",
        "CS1501" when message.Contains("GetLength") =>
            "GetLength needs a number in the ( ): grid.GetLength(0) for the rows, grid.GetLength(1) for the columns.",
        "CS1061" when message.Contains("'getLength'") || message.Contains("'Getlength'") =>
            "It is GetLength, with a capital G and a capital L.",
        "CS1061" or "CS0117" when message.Contains("'Rows'") || message.Contains("'Columns'") || message.Contains("'Count'") =>
            "Use grid.GetLength(0) for the number of rows and grid.GetLength(1) for the number of columns.",
        "CS0029" or "CS0266" when message.Contains("'int[*,*]' to 'int'") =>
            "This is the whole grid. Use grid[row, col] to get one number from it.",
        "CS0019" when message.Contains("'int[*,*]'") =>
            "One side is the whole grid. Use grid[row, col] to get one number from it.",
        "CS1012" or "CS0019" when message.Contains("character literal") || message.Contains("'char'") =>
            "Strings use double quotes, like \"X\". Single quotes ('X') are for a single char.",
        "CS0029" when message.Contains("'char' to 'string'") =>
            "Strings use double quotes, like \"X\". Single quotes ('X') are for a single char.",
        "CS0103" => "C# cares about upper and lower case, and only knows names that exist in this method " +
                    "(like its parameters) or that you created with a variable.",
        _ => null,
    };

    // Plain-language tips for the ways grid code usually goes wrong.
    static IEnumerable<string> TipsFor(WriteResult r)
    {
        var got = r.Rows.Where(x => !x.Ok).Select(x => x.Got).ToList();
        if (got.Any(g => g.Contains("IndexOutOfRangeException")))
            yield return "Your code used a row or column outside the grid. Rows go from 0 to GetLength(0) - 1, " +
                         "and columns from 0 to GetLength(1) - 1. Check that you didn't mix up rows and columns.";
        if (got.Any(g => g.StartsWith("never ends: a loop")))
            yield return "A loop never stopped. Check that each loop changes its own variable, " +
                         "like row = row + 1 in the row loop and col = col + 1 in the column loop.";
        if (got.Any(g => g.StartsWith("never ends: a method")))
            yield return "Your method keeps calling itself. Make sure it stops.";
        if (got.Any(g => g.StartsWith("changed ")))
            yield return "Your code changed the grid. This method should only look at it.";
        if (got.Any(g => g.Contains("NotImplementedException")))
            yield return "This calls one of your other methods that isn't done yet or doesn't compile.";
    }
}
