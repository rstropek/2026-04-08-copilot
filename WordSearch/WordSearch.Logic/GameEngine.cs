namespace WordSearch.Logic;

public enum GuessResult
{
    Correct,
    AlreadyFound,
    NotAWord,
    InvalidLine,
}

public class GameEngine
{
    public static readonly IReadOnlyList<string> Words =
    [
        "COPILOT",
        "CSHARP",
        "DOTNET",
        "CONSOLE",
        "GRID",
        "SEARCH",
        "WORD",
        "LETTER",
        "PUZZLE",
        "GAME",
    ];

    public Grid Grid { get; }
    public IReadOnlySet<string> FoundWords => _foundWords;
    public int Attempts { get; private set; }
    public bool IsComplete => _foundWords.Count == Words.Count;

    private readonly HashSet<string> _foundWords = [];

    public GameEngine(Random? zufallszahl = null)
    {
        zufallszahl ??= Random.Shared;
        Grid = new Grid();

        foreach (var wort in Words)
            Grid.PlaceWord(wort, zufallszahl);

        Grid.FillRandom(zufallszahl);
    }

    /// <summary>
    /// Submits a guess defined by two 1-based grid coordinates.
    /// Every call (even invalid ones) counts as an attempt only when the line is valid;
    /// out-of-bounds / malformed lines do not increment the attempt counter.
    /// </summary>
    public GuessResult SubmitGuess(int zeile1, int spalte1, int zeile2, int spalte2)
    {
        if (!InputParser.IsValidLine(zeile1, spalte1, zeile2, spalte2))
            return GuessResult.InvalidLine;

        Attempts++;

        var zellen = Grid.GetCells(zeile1, spalte1, zeile2, spalte2);
        string vorwaerts = new string(zellen.Select(z => z.Letter).ToArray());
        string rueckwaerts = new string(zellen.Select(z => z.Letter).Reverse().ToArray());

        // Check forward then backward against hidden word list
        string? treffer = null;
        foreach (var wort in Words)
        {
            if (vorwaerts == wort || rueckwaerts == wort)
            {
                treffer = wort;
                break;
            }
        }

        if (treffer is null)
            return GuessResult.NotAWord;

        if (_foundWords.Contains(treffer))
            return GuessResult.AlreadyFound;

        _foundWords.Add(treffer);
        return GuessResult.Correct;
    }
}
