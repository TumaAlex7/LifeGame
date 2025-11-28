using LifeGame;

var testCases = new[]
{
    new PatternTestCase(
        "Still life: Block",
        new[]
        {
            "......",
            ".oo...",
            ".oo...",
            "......",
        },
        new[] { "Block" }),
    new PatternTestCase(
        "Still life: Beehive",
        new[]
        {
            ".......",
            "..oo...",
            ".o..o..",
            "..oo...",
            ".......",
        },
        new[] { "Beehive" }),
    new PatternTestCase(
        "Oscillator: Blinker",
        new[]
        {
            ".......",
            "...ooo.",
            ".......",
        },
        new[] { "Blinker" }),
    new PatternTestCase(
        "Spaceship: Glider",
        new[]
        {
            "........",
            "..o.....",
            "...o....",
            ".ooo....",
            "........",
        },
        new[] { "Glider" }),
    new PatternTestCase(
        "Noise: no match expected",
        new[]
        {
            "........",
            "...o.o..",
            "..oo....",
            "...o....",
            "........",
        },
        Array.Empty<string>())
};

var results = testCases.Select(RunTest).ToList();

Console.WriteLine();
Console.WriteLine("=== Summary ===");
foreach (var result in results)
{
    Console.WriteLine($"{result.TestName}: {(result.Success ? "SUCCESS" : "FAIL")}");
    if (!result.Success && result.Details.Count > 0)
    {
        foreach (var detail in result.Details)
            Console.WriteLine($"  - {detail}");
    }
}

static TestResult RunTest(PatternTestCase testCase)
{
    Console.WriteLine($"Running '{testCase.Name}'...");

    var height = testCase.Rows.Length;
    var width = testCase.Rows[0].Length;

    var terrain = new Terrain(width, height);
    InitializeBoard(terrain.Cells, testCase.Rows);

    var scanner = new Scanner(terrain);
    scanner.Scan(terrain.Cells);

    var detectedPatterns = CollectDetectedPatterns(scanner).ToList();
    Console.WriteLine($"  Detected: {string.Join(", ", detectedPatterns.DefaultIfEmpty("(none)"))}");

    var details = new List<string>();
    var expectedSet = testCase.ExpectedPatterns.ToHashSet(StringComparer.OrdinalIgnoreCase);
    var detectedSet = detectedPatterns.ToHashSet(StringComparer.OrdinalIgnoreCase);

    foreach (var expected in expectedSet)
    {
        if (!detectedSet.Contains(expected))
            details.Add($"Missing expected pattern '{expected}'.");
    }

    foreach (var detected in detectedSet)
    {
        if (!expectedSet.Contains(detected))
            details.Add($"Unexpected pattern '{detected}' detected.");
    }

    var success = details.Count == 0;
    Console.WriteLine(success ? "  ✔ Test passed" : "  ✘ Test failed");

    return new TestResult(testCase.Name, success, details);
}

static void InitializeBoard(BitMatrix cells, string[] rows)
{
    for (int x = 0; x < cells.Height; x++)
        for (int y = 0; y < cells.Width; y++)
            cells[x, y] = false;

    for (int row = 0; row < rows.Length; row++)
    {
        var currentRow = rows[row];
        if (currentRow.Length != rows[0].Length)
            throw new InvalidOperationException("All rows must have the same length.");

        for (int column = 0; column < currentRow.Length; column++)
        {
            var cell = currentRow[column];
            if (cell is 'o' or 'O' or 'x' or 'X' or '#')
                cells[row, column] = true;
        }
    }
}

static IEnumerable<string> CollectDetectedPatterns(Scanner scanner)
{
    var set = new HashSet<int>();
    for (int x = 0; x < scanner.Height; x++)
    {
        for (int y = 0; y < scanner.Width; y++)
        {
            var key = scanner.PatternMatches[x, y];
            if (key >= 0 && set.Add(key))
                yield return scanner.Patterns[key].Name;
        }
    }
}

record PatternTestCase(string Name, string[] Rows, string[] ExpectedPatterns);

record TestResult(string TestName, bool Success, List<string> Details);
