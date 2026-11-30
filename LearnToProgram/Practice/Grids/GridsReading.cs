namespace LearnToProgram.Practice.Grids;

// Questions for the 2D Arrays 1 page: students read a short piece of code and choose or type what it
// prints or what the grid looks like afterwards. No code is written. See Practice/Reading.cs.
//
// In Run, p(...) stands for Console.WriteLine(...). Rows(grid) prints a 2D array one row per line, like "1 2 3".
// Steps are written as i = i + 1, not i++ or i += 1, since students may not know the short forms.

public static class GridsReading
{
    public const string Crash = "Error: the program crashes";

    public static readonly ReadLevel[] Levels =
    {
        new(1, "Rows and columns",
            "<code>grid[row, col]</code>: the row first, then the column, both starting at 0. " +
            "<code>grid.GetLength(0)</code> is the number of rows, <code>grid.GetLength(1)</code> the number of columns, " +
            "and <code>grid.Length</code> the number of cells in the whole grid.",
            "קודם השורה ואחר כך העמודה, ושתיהן מתחילות ב־0. GetLength(0) הוא מספר השורות, ו־GetLength(1) מספר העמודות."),
        new(2, "Loops over a grid",
            "To visit every cell, put one loop inside another. " +
            "The outer loop changes slowly and the inner loop changes fast: for each row, the inner loop goes over all the columns.",
            "כדי לעבור על כל התאים שמים לולאה בתוך לולאה. הלולאה החיצונית מתקדמת לאט, והפנימית עוברת על כל העמודות בכל שורה."),
        new(3, "Words and arrows",
            "A grid can hold strings too, like a seating chart. Compare strings with <code>==</code>.",
            "טבלה יכולה להכיל גם מחרוזות, כמו מפת ישיבה. משווים מחרוזות עם ==."),
        new(4, "Challenge: swap across the diagonal",
            "These loops swap <code>grid[row, col]</code> with <code>grid[col, row]</code>. " +
            "Remember that a swap done twice puts things back.",
            "הלולאות מחליפות בין grid[row, col] ל־grid[col, row]. החלפה שנעשית פעמיים מחזירה את המצב לקדמותו."),
    };

    static string[] L(params string[] lines) => lines;
    static string[] L(params int[] lines) => lines.Select(n => n.ToString()).ToArray();

    public static string[] Rows(int[,] grid) =>
        Enumerable.Range(0, grid.GetLength(0))
            .Select(r => string.Join(" ", Enumerable.Range(0, grid.GetLength(1)).Select(c => grid[r, c])))
            .ToArray();

    static int[,] G(params int[][] rows)
    {
        var grid = new int[rows.Length, rows[0].Length];
        for (int r = 0; r < rows.Length; r++)
            for (int c = 0; c < rows[0].Length; c++)
                grid[r, c] = rows[r][c];
        return grid;
    }

    static readonly int[,] Grid123 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
    static readonly int[,] Grid147 = { { 1, 4, 7 }, { 2, 5, 8 }, { 3, 6, 9 } };
    static readonly int[,] Grid987 = { { 9, 8, 7 }, { 6, 5, 4 }, { 3, 2, 1 } };
    static readonly int[,] Grid111 = { { 1, 2, 3 }, { 2, 5, 6 }, { 3, 6, 9 } };

    // Runs the code and collects what it prints. An index outside the array counts as a crash.
    static Func<string[]> Prints(Action<Action<object>> body) => () =>
    {
        var lines = new List<string>();
        try { body(x => lines.Add(x.ToString()!)); }
        catch (IndexOutOfRangeException) { lines.Add(Crash); }
        return lines.ToArray();
    };

    const string WhatPrints = "What does this code print?";
    const string WhatPrintsHe = "מה הקוד ידפיס?";
    const string WhatGrid = "What does grid look like after this code?";
    const string WhatGridHe = "איך ייראה grid אחרי הקוד?";

    static readonly string[][] None = Array.Empty<string[]>();

    public static readonly ReadQuestion[] All =
    {
        // ---------- Level 1: rows and columns ----------
        new(1, 1, ReadKind.TypeNumber, WhatPrints, WhatPrintsHe,
            """
            int[,] grid = {
                {1, 2, 3},
                {4, 5, 6},
                {7, 8, 9}
            };
            Console.WriteLine(grid[1, 2]);
            """,
            None,
            Prints(p => p(Grid123[1, 2]))),

        new(2, 1, ReadKind.Choose, WhatPrints, WhatPrintsHe,
            """
            int[,] grid = new int[2, 4];
            Console.WriteLine(grid.GetLength(0));
            Console.WriteLine(grid.GetLength(1));
            Console.WriteLine(grid.Length);
            """,
            new[] { L(2, 4, 8), L(4, 2, 8), L(2, 4, 2), L(2, 4, 6) },
            Prints(p =>
            {
                int[,] grid = new int[2, 4];
                p(grid.GetLength(0));
                p(grid.GetLength(1));
                p(grid.Length);
            })),

        new(3, 1, ReadKind.Choose, "This grid has 2 rows and 4 columns. " + WhatPrints, "בטבלה יש 2 שורות ו־4 עמודות. " + WhatPrintsHe,
            """
            int[,] grid = {
                {1, 2, 3, 4},
                {5, 6, 7, 8}
            };
            Console.WriteLine(grid[1, 3]);
            Console.WriteLine(grid[3, 1]);
            """,
            new[] { L("8", "8"), L("8", Crash), L("7", "5"), L("4", "6") },
            Prints(p =>
            {
                int[,] grid = { { 1, 2, 3, 4 }, { 5, 6, 7, 8 } };
                p(grid[1, 3]);
                p(grid[Three(), 1]);
            })),

        // ---------- Level 2: loops over a grid ----------
        new(4, 2, ReadKind.Choose, WhatPrints, WhatPrintsHe,
            """
            int[,] grid = {
                {1, 2, 3},
                {4, 5, 6}
            };
            string s = "";
            for (int row = 0; row < 2; row = row + 1)
            {
                for (int col = 0; col < 3; col = col + 1)
                {
                    s = s + grid[row, col];
                }
            }
            Console.WriteLine(s);
            """,
            new[] { L("123456"), L("142536"), L("654321"), L("12345") },
            Prints(p =>
            {
                int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };
                string s = "";
                for (int row = 0; row < 2; row = row + 1)
                    for (int col = 0; col < 3; col = col + 1)
                        s = s + grid[row, col];
                p(s);
            })),

        new(5, 2, ReadKind.Choose, "The same grid, but now the outer loop goes over the columns. " + WhatPrints,
            "אותה טבלה, אבל עכשיו הלולאה החיצונית עוברת על העמודות. " + WhatPrintsHe,
            """
            int[,] grid = {
                {1, 2, 3},
                {4, 5, 6}
            };
            string s = "";
            for (int col = 0; col < 3; col = col + 1)
            {
                for (int row = 0; row < 2; row = row + 1)
                {
                    s = s + grid[row, col];
                }
            }
            Console.WriteLine(s);
            """,
            new[] { L("123456"), L("142536"), L("415263"), L("135246") },
            Prints(p =>
            {
                int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };
                string s = "";
                for (int col = 0; col < 3; col = col + 1)
                    for (int row = 0; row < 2; row = row + 1)
                        s = s + grid[row, col];
                p(s);
            })),

        new(6, 2, ReadKind.Choose, WhatGrid, WhatGridHe,
            """
            int[,] grid = new int[3, 4];
            for (int row = 0; row < 3; row = row + 1)
            {
                for (int col = 0; col < 4; col = col + 1)
                {
                    grid[row, col] = row * col;
                }
            }
            """,
            new[]
            {
                Rows(G(new[] { 0, 0, 0, 0 }, new[] { 0, 1, 2, 3 }, new[] { 0, 2, 4, 6 })),
                Rows(G(new[] { 0, 1, 2, 3 }, new[] { 1, 2, 3, 4 }, new[] { 2, 3, 4, 5 })),
                Rows(G(new[] { 1, 2, 3, 4 }, new[] { 2, 4, 6, 8 }, new[] { 3, 6, 9, 12 })),
                Rows(G(new[] { 0, 0, 0 }, new[] { 0, 1, 2 }, new[] { 0, 2, 4 }, new[] { 0, 3, 6 })),
            },
            Prints(p =>
            {
                int[,] grid = new int[3, 4];
                for (int row = 0; row < 3; row = row + 1)
                    for (int col = 0; col < 4; col = col + 1)
                        grid[row, col] = row * col;
                foreach (var line in Rows(grid)) p(line);
            })),

        new(7, 2, ReadKind.TypeNumber, WhatPrints, WhatPrintsHe,
            """
            int[,] grid = {
                {1, 2, 3},
                {4, 5, 6},
                {7, 8, 9}
            };
            int sum = 0;
            for (int i = 0; i < 3; i = i + 1)
            {
                sum = sum + grid[i, 2 - i];
            }
            Console.WriteLine(sum);
            """,
            None,
            Prints(p =>
            {
                int sum = 0;
                for (int i = 0; i < 3; i = i + 1) sum = sum + Grid123[i, 2 - i];
                p(sum);
            })),

        // ---------- Level 3: words and arrows ----------
        new(8, 3, ReadKind.Choose, "Two students swap seats. " + WhatPrints, "שני תלמידים מתחלפים במקומות. " + WhatPrintsHe,
            """
            string[,] seats = {
                {"Dana", "Omer", "Noa"},
                {"Yael", "Itai", "Maya"}
            };
            string temp = seats[0, 1];
            seats[0, 1] = seats[1, 2];
            seats[1, 2] = temp;
            for (int col = 0; col < 3; col = col + 1)
            {
                Console.WriteLine(seats[0, col]);
            }
            """,
            new[] { L("Dana", "Omer", "Noa"), L("Dana", "Maya", "Noa"), L("Dana", "Itai", "Noa"), L("Yael", "Itai", "Omer") },
            Prints(p =>
            {
                string[,] seats = { { "Dana", "Omer", "Noa" }, { "Yael", "Itai", "Maya" } };
                string temp = seats[0, 1];
                seats[0, 1] = seats[1, 2];
                seats[1, 2] = temp;
                for (int col = 0; col < 3; col = col + 1) p(seats[0, col]);
            })),

        new(9, 3, ReadKind.Choose,
            "Each cell holds an arrow: \"R\" right, \"L\" left, \"D\" down, \"U\" up. " + WhatPrints,
            "בכל תא יש חץ: R ימינה, L שמאלה, D למטה, U למעלה. " + WhatPrintsHe,
            """
            string[,] arrows = {
                {"R", "D", "L"},
                {"D", "R", "U"},
                {"R", "U", "L"}
            };
            int row = 0;
            int col = 0;
            for (int step = 0; step < 5; step = step + 1)
            {
                string a = arrows[row, col];
                if (a == "R")
                {
                    col = col + 1;
                }
                else if (a == "L")
                {
                    col = col - 1;
                }
                else if (a == "D")
                {
                    row = row + 1;
                }
                else
                {
                    row = row - 1;
                }
            }
            Console.WriteLine(row + ", " + col);
            """,
            new[] { L("0, 1"), L("1, 2"), L("0, 2"), L("2, 2") },
            Prints(p =>
            {
                string[,] arrows = { { "R", "D", "L" }, { "D", "R", "U" }, { "R", "U", "L" } };
                int row = 0;
                int col = 0;
                for (int step = 0; step < 5; step = step + 1)
                {
                    string a = arrows[row, col];
                    if (a == "R") col = col + 1;
                    else if (a == "L") col = col - 1;
                    else if (a == "D") row = row + 1;
                    else row = row - 1;
                }
                p(row + ", " + col);
            })),

        // ---------- Level 4: challenge ----------
        new(10, 4, ReadKind.Choose, "This code swaps grid[row, col] with grid[col, row]. " + WhatGrid, WhatGridHe,
            """
            int[,] grid = {
                {1, 2, 3},
                {4, 5, 6},
                {7, 8, 9}
            };
            for (int row = 0; row < 3; row = row + 1)
            {
                for (int col = 0; col < 3; col = col + 1)
                {
                    int temp = grid[row, col];
                    grid[row, col] = grid[col, row];
                    grid[col, row] = temp;
                }
            }
            """,
            new[] { Rows(Grid123), Rows(Grid147), Rows(Grid987), Rows(Grid111) },
            Prints(p =>
            {
                var grid = (int[,])Grid123.Clone();
                for (int row = 0; row < 3; row = row + 1)
                {
                    for (int col = 0; col < 3; col = col + 1)
                    {
                        int temp = grid[row, col];
                        grid[row, col] = grid[col, row];
                        grid[col, row] = temp;
                    }
                }
                foreach (var line in Rows(grid)) p(line);
            })),

        new(11, 4, ReadKind.Choose, "Now col starts at row + 1. " + WhatGrid, WhatGridHe,
            """
            int[,] grid = {
                {1, 2, 3},
                {4, 5, 6},
                {7, 8, 9}
            };
            for (int row = 0; row < 3; row = row + 1)
            {
                for (int col = row + 1; col < 3; col = col + 1)
                {
                    int temp = grid[row, col];
                    grid[row, col] = grid[col, row];
                    grid[col, row] = temp;
                }
            }
            """,
            new[] { Rows(Grid123), Rows(Grid147), Rows(Grid987), Rows(Grid111) },
            Prints(p =>
            {
                var grid = (int[,])Grid123.Clone();
                for (int row = 0; row < 3; row = row + 1)
                {
                    for (int col = row + 1; col < 3; col = col + 1)
                    {
                        int temp = grid[row, col];
                        grid[row, col] = grid[col, row];
                        grid[col, row] = temp;
                    }
                }
                foreach (var line in Rows(grid)) p(line);
            })),
    };

    // 3, but hidden from the compiler so it doesn't warn about an index it can see is too big.
    static int Three() => 3;

    public static IEnumerable<string> Validate() => Reading.Validate(All);
}
