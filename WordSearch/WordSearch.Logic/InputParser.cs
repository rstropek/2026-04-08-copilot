namespace WordSearch.Logic;

public static class InputParser
{
    /// <summary>
    /// Tries to parse a line of input into four integers representing two 1-based grid coordinates.
    /// Expected format: "row1 col1 row2 col2"
    /// </summary>
    public static bool TryParse(string zeile, out (int r1, int c1, int r2, int c2) koordinaten)
    {
        koordinaten = default;
        if (string.IsNullOrWhiteSpace(zeile))
            return false;

        var teile = zeile.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (teile.Length != 4)
            return false;

        if (!int.TryParse(teile[0], out int zeile1) ||
            !int.TryParse(teile[1], out int spalte1) ||
            !int.TryParse(teile[2], out int zeile2) ||
            !int.TryParse(teile[3], out int spalte2))
            return false;

        koordinaten = (zeile1, spalte1, zeile2, spalte2);
        return true;
    }

    /// <summary>
    /// Returns true when both coordinates are within [1..Grid.Size] and the
    /// cells between them form a valid horizontal, vertical, or diagonal line.
    /// </summary>
    public static bool IsValidLine(int zeile1, int spalte1, int zeile2, int spalte2)
    {
        if (zeile1 < 1 || zeile1 > Grid.Size || spalte1 < 1 || spalte1 > Grid.Size)
            return false;
        if (zeile2 < 1 || zeile2 > Grid.Size || spalte2 < 1 || spalte2 > Grid.Size)
            return false;
        if (zeile1 == zeile2 && spalte1 == spalte2)
            return false; // single cell is not a word

        int deltaZeile = Math.Abs(zeile2 - zeile1);
        int deltaSpalte = Math.Abs(spalte2 - spalte1);

        // Valid if horizontal (dr==0), vertical (dc==0), or a true diagonal (dr==dc)
        return deltaZeile == 0 || deltaSpalte == 0 || deltaZeile == deltaSpalte;
    }
}
