namespace LearnToProgram.Practice.Grids;

// C# source that is compiled in the browser together with the students' methods.
// It is plain text here, not part of this app. HarnessRunner adds the guard that stops endless loops.
// Each case in Run must have as many tests as the problem's TestCount in GridsProblems.
// In the tests a grid is shown like {{1, 2, 3}, {4, 5, 6}}, and a tic-tac-toe board like XO./.X./..O
static class GridsSource
{
    public const string Header = """
        using System;
        using System.Collections.Generic;

        """;

    // Shared by every harness: making and showing grids, and Check, which runs one test.
    const string Common = """
            static List<string[]> rows;

            static int[,] G(params int[][] lines)
            {
                int[,] grid = new int[lines.Length, lines[0].Length];
                for (int r = 0; r < lines.Length; r++)
                    for (int c = 0; c < lines[0].Length; c++)
                        grid[r, c] = lines[r][c];
                return grid;
            }

            static int[] W(params int[] cells) { return cells; }

            // A tic-tac-toe board from three rows, like "XO.", where . is an empty square ("").
            static string[,] B(string row0, string row1, string row2)
            {
                string[] rowText = { row0, row1, row2 };
                string[,] board = new string[3, 3];
                for (int r = 0; r < 3; r++)
                    for (int c = 0; c < 3; c++)
                        board[r, c] = rowText[r][c] == '.' ? "" : rowText[r][c].ToString();
                return board;
            }

            static string Text(object x)
            {
                if (x == null) return "null";
                if (x is bool) return (bool)x ? "true" : "false";
                if (x is string[,])
                {
                    string[,] b = (string[,])x;
                    List<string> lines = new List<string>();
                    for (int r = 0; r < b.GetLength(0); r++)
                    {
                        string line = "";
                        for (int c = 0; c < b.GetLength(1); c++)
                            line += string.IsNullOrEmpty(b[r, c]) ? "." : b[r, c];
                        lines.Add(line);
                    }
                    return string.Join("/", lines);
                }
                if (x is int[,])
                {
                    int[,] g = (int[,])x;
                    List<string> lines = new List<string>();
                    for (int r = 0; r < g.GetLength(0); r++)
                    {
                        List<string> cells = new List<string>();
                        for (int c = 0; c < g.GetLength(1); c++) cells.Add(g[r, c].ToString());
                        lines.Add("{" + string.Join(", ", cells) + "}");
                    }
                    return "{" + string.Join(", ", lines) + "}";
                }
                return x.ToString();
            }

            // Each row: the call, what the student's code gave, the expected answer, "1" if they match.
            // The grid must be the same afterwards: these methods only look at it.
            static void Check(string call, object grid, Func<object> run, object expected)
            {
                string before = Text(grid);
                string exp = Text(expected);
                string result;
                bool ok;
                __Guard.Reset();
                try
                {
                    result = Text(run());
                    if (Text(grid) != before) result = "changed the grid to " + Text(grid);
                    ok = result == exp;
                }
                catch (__LoopNeverEnds)
                {
                    ok = false;
                    result = "never ends: a loop went around " + __Guard.MaxLoops.ToString("N0") + " times";
                }
                catch (__TooManyCalls)
                {
                    ok = false;
                    result = "never ends: a method called itself " + __Guard.MaxCalls + " times";
                }
                catch (Exception e)
                {
                    ok = false;
                    result = "CRASHED: " + e.GetType().Name;
                }
                rows.Add(new[] { call, result, exp, ok ? "1" : "0" });
            }

            static void T(string name, int[,] grid, object expected, Func<int[,], object> f)
            {
                Check(name + "(" + Text(grid) + ")", grid, () => f(grid), expected);
            }

            static void T(string name, int[,] grid, int n, object expected, Func<int[,], int, object> f)
            {
                Check(name + "(" + Text(grid) + ", " + n + ")", grid, () => f(grid, n), expected);
            }

            static void TestBoard(string name, string[,] board, string player, bool expected, Func<string[,], string, bool> f)
            {
                Check(name + "(" + Text(board) + ", \"" + player + "\")", board, () => f(board, player), expected);
            }
        """;

    public const string WholeHarness = """

        public static class __Harness
        {
            public static string[][] Run(string id)
            {
                rows = new List<string[]>();
                switch (id)
                {
                    case "1":
                        T("GetCenter", G(W(1, 2, 3), W(4, 5, 6), W(7, 8, 9)), 5, g => Student.GetCenter(g));
                        T("GetCenter", G(W(0, 0, 0), W(0, -4, 0), W(0, 0, 0)), -4, g => Student.GetCenter(g));
                        T("GetCenter", G(W(9, 8, 7), W(6, 3, 4), W(5, 2, 1)), 3, g => Student.GetCenter(g));
                        break;
                    case "2":
                        T("BottomRight", G(W(1, 2, 3), W(4, 5, 6)), 6, g => Student.BottomRight(g));
                        T("BottomRight", G(W(7)), 7, g => Student.BottomRight(g));
                        T("BottomRight", G(W(1, 2), W(3, 4), W(5, 9)), 9, g => Student.BottomRight(g));
                        T("BottomRight", G(W(4, 8, 15, 16)), 16, g => Student.BottomRight(g));
                        break;
                    case "3":
                        T("Sum", G(W(1, 2, 3), W(4, 5, 6)), 21, g => Student.Sum(g));
                        T("Sum", G(W(7)), 7, g => Student.Sum(g));
                        T("Sum", G(W(1, -1), W(2, -2), W(3, -3)), 0, g => Student.Sum(g));
                        T("Sum", G(W(10, 20, 30, 40)), 100, g => Student.Sum(g));
                        break;
                    case "4":
                        T("CountAbove", G(W(1, 5), W(8, 3)), 4, 2, (g, n) => Student.CountAbove(g, n));
                        T("CountAbove", G(W(1, 5, 8), W(3, 9, 2)), 8, 1, (g, n) => Student.CountAbove(g, n));
                        T("CountAbove", G(W(4, 4), W(4, 4)), 3, 4, (g, n) => Student.CountAbove(g, n));
                        T("CountAbove", G(W(1, 2, 3)), 5, 0, (g, n) => Student.CountAbove(g, n));
                        T("CountAbove", G(W(-2), W(-1), W(0)), -2, 2, (g, n) => Student.CountAbove(g, n));
                        break;
                    case "5":
                        T("Max", G(W(3, 9, 2), W(1, 4, 7)), 9, g => Student.Max(g));
                        T("Max", G(W(7)), 7, g => Student.Max(g));
                        T("Max", G(W(-5, -1), W(-9, -3)), -1, g => Student.Max(g));
                        T("Max", G(W(1, 2), W(3, 4), W(5, 6)), 6, g => Student.Max(g));
                        T("Max", G(W(8, 1, 1), W(1, 1, 1)), 8, g => Student.Max(g));
                        break;
                    case "6":
                        T("Contains", G(W(1, 2, 3), W(4, 5, 6)), 6, true, (g, n) => Student.Contains(g, n));
                        T("Contains", G(W(1, 2, 3), W(4, 5, 6)), 1, true, (g, n) => Student.Contains(g, n));
                        T("Contains", G(W(1, 2, 3), W(4, 5, 6)), 7, false, (g, n) => Student.Contains(g, n));
                        T("Contains", G(W(1, 2), W(3, 4), W(5, 6)), 5, true, (g, n) => Student.Contains(g, n));
                        T("Contains", G(W(0)), 1, false, (g, n) => Student.Contains(g, n));
                        break;
                }
                return rows.ToArray();
            }

        """ + Common + "\n}\n";

    public const string LinesHarness = """

        public static class __Harness
        {
            public static string[][] Run(string id)
            {
                rows = new List<string[]>();
                switch (id)
                {
                    case "1":
                        T("RowSum", G(W(1, 2, 3), W(4, 5, 6)), 0, 6, (g, n) => Student.RowSum(g, n));
                        T("RowSum", G(W(1, 2, 3), W(4, 5, 6)), 1, 15, (g, n) => Student.RowSum(g, n));
                        T("RowSum", G(W(1, 2), W(3, 4), W(5, 6)), 2, 11, (g, n) => Student.RowSum(g, n));
                        T("RowSum", G(W(7)), 0, 7, (g, n) => Student.RowSum(g, n));
                        T("RowSum", G(W(1, 2, 3, 4)), 0, 10, (g, n) => Student.RowSum(g, n));
                        break;
                    case "2":
                        T("ColSum", G(W(1, 2, 3), W(4, 5, 6)), 0, 5, (g, n) => Student.ColSum(g, n));
                        T("ColSum", G(W(1, 2, 3), W(4, 5, 6)), 2, 9, (g, n) => Student.ColSum(g, n));
                        T("ColSum", G(W(1, 2), W(3, 4), W(5, 6)), 1, 12, (g, n) => Student.ColSum(g, n));
                        T("ColSum", G(W(7)), 0, 7, (g, n) => Student.ColSum(g, n));
                        T("ColSum", G(W(1), W(2), W(3), W(4)), 0, 10, (g, n) => Student.ColSum(g, n));
                        break;
                    case "3":
                        T("MainDiagonalSum", G(W(1, 2, 3), W(4, 5, 6), W(7, 8, 9)), 15, g => Student.MainDiagonalSum(g));
                        T("MainDiagonalSum", G(W(7)), 7, g => Student.MainDiagonalSum(g));
                        T("MainDiagonalSum", G(W(1, 2), W(3, 4)), 5, g => Student.MainDiagonalSum(g));
                        T("MainDiagonalSum", G(W(1, 9, 9, 9), W(9, 2, 9, 9), W(9, 9, 3, 9), W(9, 9, 9, 4)), 10, g => Student.MainDiagonalSum(g));
                        break;
                    case "4":
                        T("SecondDiagonalSum", G(W(1, 2, 3), W(4, 5, 6), W(7, 8, 10)), 15, g => Student.SecondDiagonalSum(g));
                        T("SecondDiagonalSum", G(W(7)), 7, g => Student.SecondDiagonalSum(g));
                        T("SecondDiagonalSum", G(W(1, 2), W(3, 5)), 5, g => Student.SecondDiagonalSum(g));
                        T("SecondDiagonalSum", G(W(0, 0, 0, 1), W(0, 0, 2, 0), W(0, 3, 0, 0), W(4, 0, 0, 0)), 10, g => Student.SecondDiagonalSum(g));
                        break;
                    case "5":
                        T("IsSymmetric", G(W(1, 2), W(2, 1)), true, g => Student.IsSymmetric(g));
                        T("IsSymmetric", G(W(1, 2), W(3, 1)), false, g => Student.IsSymmetric(g));
                        T("IsSymmetric", G(W(1, 2, 3), W(2, 5, 6), W(3, 6, 9)), true, g => Student.IsSymmetric(g));
                        T("IsSymmetric", G(W(1, 2, 3), W(4, 5, 6), W(7, 8, 9)), false, g => Student.IsSymmetric(g));
                        T("IsSymmetric", G(W(7)), true, g => Student.IsSymmetric(g));
                        T("IsSymmetric", G(W(1, 2, 3), W(2, 5, 6), W(3, 0, 9)), false, g => Student.IsSymmetric(g));
                        break;
                    case "6":
                        T("IsMagicSquare", G(W(2, 7, 6), W(9, 5, 1), W(4, 3, 8)), true, g => Student.IsMagicSquare(g));
                        T("IsMagicSquare", G(W(8, 1, 6), W(3, 5, 7), W(4, 9, 2)), true, g => Student.IsMagicSquare(g));
                        T("IsMagicSquare", G(W(1, 2, 3), W(4, 5, 6), W(7, 8, 9)), false, g => Student.IsMagicSquare(g));
                        T("IsMagicSquare", G(W(1, 1), W(1, 1)), true, g => Student.IsMagicSquare(g));
                        T("IsMagicSquare", G(W(7)), true, g => Student.IsMagicSquare(g));
                        T("IsMagicSquare", G(W(1, 2, 3), W(2, 3, 1), W(3, 1, 2)), false, g => Student.IsMagicSquare(g));
                        T("IsMagicSquare", G(W(1, 5), W(2, 4)), false, g => Student.IsMagicSquare(g));
                        T("IsMagicSquare", G(W(16, 3, 2, 13), W(5, 10, 11, 8), W(9, 6, 7, 12), W(4, 15, 14, 1)), true, g => Student.IsMagicSquare(g));
                        break;
                }
                return rows.ToArray();
            }

        """ + Common + "\n}\n";

    public const string BoardHarness = """

        public static class __Harness
        {
            public static string[][] Run(string id)
            {
                rows = new List<string[]>();
                switch (id)
                {
                    case "1":
                        TestBoard("TopRowWins", B("XXX", "O.O", "..."), "X", true, Student.TopRowWins);
                        TestBoard("TopRowWins", B("XXX", "O.O", "..."), "O", false, Student.TopRowWins);
                        TestBoard("TopRowWins", B("OOO", "XX.", "X.."), "O", true, Student.TopRowWins);
                        TestBoard("TopRowWins", B("XXO", "...", "..."), "X", false, Student.TopRowWins);
                        TestBoard("TopRowWins", B("...", "XXX", "OO."), "X", false, Student.TopRowWins);
                        TestBoard("TopRowWins", B("X..", "X..", "X.."), "X", false, Student.TopRowWins);
                        break;
                    case "2":
                        TestBoard("DiagonalWins", B("X..", ".X.", "..X"), "X", true, Student.DiagonalWins);
                        TestBoard("DiagonalWins", B("..O", ".O.", "O.."), "O", true, Student.DiagonalWins);
                        TestBoard("DiagonalWins", B("..O", ".O.", "O.."), "X", false, Student.DiagonalWins);
                        TestBoard("DiagonalWins", B("XXX", "...", "..."), "X", false, Student.DiagonalWins);
                        TestBoard("DiagonalWins", B("X..", ".O.", "..X"), "X", false, Student.DiagonalWins);
                        TestBoard("DiagonalWins", B("O.X", ".X.", "X.O"), "X", true, Student.DiagonalWins);
                        TestBoard("DiagonalWins", B("...", "...", "..."), "X", false, Student.DiagonalWins);
                        break;
                    case "3":
                        TestBoard("Wins", B("XXX", "OO.", "..."), "X", true, Student.Wins);
                        TestBoard("Wins", B("X.X", "OOO", "X.."), "O", true, Student.Wins);
                        TestBoard("Wins", B("O.O", ".O.", "XXX"), "X", true, Student.Wins);
                        TestBoard("Wins", B("XO.", "XO.", "X.."), "X", true, Student.Wins);
                        TestBoard("Wins", B("XO.", ".OX", "XO."), "O", true, Student.Wins);
                        TestBoard("Wins", B("O.X", "O.X", "..X"), "X", true, Student.Wins);
                        TestBoard("Wins", B("O.X", ".O.", "X.O"), "O", true, Student.Wins);
                        TestBoard("Wins", B("O.X", ".X.", "X.O"), "X", true, Student.Wins);
                        TestBoard("Wins", B("XOX", "XOO", "OXX"), "X", false, Student.Wins);
                        TestBoard("Wins", B("XOX", "XOO", "OXX"), "O", false, Student.Wins);
                        break;
                }
                return rows.ToArray();
            }

        """ + Common + "\n}\n";
}
