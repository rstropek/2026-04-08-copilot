namespace WordSearch.Logic;

public class Grid
{
    public const int Size = 20;

    private readonly char[,] _cells = new char[Size, Size];
    private readonly List<PlacedWord> _placedWords = [];

    public IReadOnlyList<PlacedWord> PlacedWords => _placedWords;

    // 8 possible directions: (deltaRow, deltaCol)
    private static readonly (int dr, int dc)[] Directions =
    [
        (0,  1),  // right
        (0, -1),  // left
        (1,  0),  // down
        (-1, 0),  // up
        (1,  1),  // down-right
        (1, -1),  // down-left
        (-1, 1),  // up-right
        (-1,-1),  // up-left
    ];

    /// <summary>
    /// Attempts to place a word in the grid at a random position and direction.
    /// Throws InvalidOperationException if no valid placement is found after many tries.
    /// </summary>
    public void PlaceWord(string wort, Random zufallszahl)
    {
        const int MaxAttempts = 10_000;

        for (int versuch = 0; versuch < MaxAttempts; versuch++)
        {
            var (deltaZeile, deltaSpalte) = Directions[zufallszahl.Next(Directions.Length)];
            int startZeile = zufallszahl.Next(Size);
            int startSpalte = zufallszahl.Next(Size);

            if (CanPlace(wort, startZeile, startSpalte, deltaZeile, deltaSpalte))
            {
                WriteWord(wort, startZeile, startSpalte, deltaZeile, deltaSpalte);
                _placedWords.Add(new PlacedWord(wort, startZeile, startSpalte, deltaZeile, deltaSpalte));
                return;
            }
        }

        throw new InvalidOperationException($"Could not place word '{wort}' after {MaxAttempts} attempts.");
    }

    private bool CanPlace(string wort, int zeile, int spalte, int deltaZeile, int deltaSpalte)
    {
        int endeZeile = zeile + deltaZeile * (wort.Length - 1);
        int endeSpalte = spalte + deltaSpalte * (wort.Length - 1);

        if (endeZeile < 0 || endeZeile >= Size || endeSpalte < 0 || endeSpalte >= Size)
            return false;

        for (int i = 0; i < wort.Length; i++)
        {
            char vorhandenes = _cells[zeile + deltaZeile * i, spalte + deltaSpalte * i];
            if (vorhandenes != '\0' && vorhandenes != wort[i])
                return false;
        }

        return true;
    }

    private void WriteWord(string wort, int zeile, int spalte, int deltaZeile, int deltaSpalte)
    {
        for (int i = 0; i < wort.Length; i++)
            _cells[zeile + deltaZeile * i, spalte + deltaSpalte * i] = wort[i];
    }

    /// <summary>Fills every empty cell with a random uppercase A-Z letter.</summary>
    public void FillRandom(Random zufallszahl)
    {
        for (int zeile = 0; zeile < Size; zeile++)
            for (int spalte = 0; spalte < Size; spalte++)
                if (_cells[zeile, spalte] == '\0')
                    _cells[zeile, spalte] = (char)('A' + zufallszahl.Next(26));
    }

    /// <summary>Returns the letter at the given 1-based cell.</summary>
    public char GetLetter(int zeile1Basiert, int spalte1Basiert) =>
        _cells[zeile1Basiert - 1, spalte1Basiert - 1];

    /// <summary>
    /// Returns all cells (1-based) along the straight line from (r1,c1) to (r2,c2) inclusive.
    /// Assumes the line has already been validated as straight.
    /// </summary>
    public IReadOnlyList<(int Row, int Col, char Letter)> GetCells(int zeile1, int spalte1, int zeile2, int spalte2)
    {
        int deltaZeile = Math.Sign(zeile2 - zeile1);
        int deltaSpalte = Math.Sign(spalte2 - spalte1);
        int schritte = Math.Max(Math.Abs(zeile2 - zeile1), Math.Abs(spalte2 - spalte1));

        var ergebnis = new List<(int, int, char)>(schritte + 1);
        for (int i = 0; i <= schritte; i++)
        {
            int zeile = zeile1 + deltaZeile * i;
            int spalte = spalte1 + deltaSpalte * i;
            ergebnis.Add((zeile, spalte, _cells[zeile - 1, spalte - 1]));
        }
        return ergebnis;
    }
}
