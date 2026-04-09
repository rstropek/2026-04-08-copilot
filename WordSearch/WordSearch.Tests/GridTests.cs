using WordSearch.Logic;

namespace WordSearch.Tests;

public class GridTests
{
    [Fact]
    public void PlaceWord_LettersAppearCorrectlyInGrid()
    {
        var zufallszahl = new Random(42);
        var raster = new Grid();
        raster.PlaceWord("GAME", zufallszahl);

        // The placed word should be readable from the placed position
        var platziert = raster.PlacedWords.Single();
        for (int i = 0; i < platziert.Word.Length; i++)
        {
            int z = platziert.StartRow + platziert.DeltaRow * i + 1; // convert to 1-based
            int sp = platziert.StartCol + platziert.DeltaCol * i + 1;
            Assert.Equal(platziert.Word[i], raster.GetLetter(z, sp));
        }
    }

    [Fact]
    public void PlaceWord_RecordsPlacedWord()
    {
        var zufallszahl = new Random(42);
        var raster = new Grid();
        raster.PlaceWord("GRID", zufallszahl);

        Assert.Single(raster.PlacedWords);
        Assert.Equal("GRID", raster.PlacedWords[0].Word);
    }

    [Fact]
    public void FillRandom_LeavesNoEmptyCells()
    {
        var zufallszahl = new Random(42);
        var raster = new Grid();
        raster.FillRandom(zufallszahl);

        for (int z = 1; z <= Grid.Size; z++)
            for (int sp = 1; sp <= Grid.Size; sp++)
                Assert.NotEqual('\0', raster.GetLetter(z, sp));
    }

    [Fact]
    public void GetCells_HorizontalLine_ReturnsCorrectLetters()
    {
        var zufallszahl = new Random(1);
        var raster = new Grid();
        raster.PlaceWord("WORD", zufallszahl);
        raster.FillRandom(zufallszahl);

        var platziert = raster.PlacedWords.Single();

        // Re-read using GetCells with 1-based coordinates
        int z1 = platziert.StartRow + 1;
        int sp1 = platziert.StartCol + 1;
        int z2 = z1 + platziert.DeltaRow * (platziert.Word.Length - 1);
        int sp2 = sp1 + platziert.DeltaCol * (platziert.Word.Length - 1);

        var zellen = raster.GetCells(z1, sp1, z2, sp2);
        string extrahiert = new string(zellen.Select(x => x.Letter).ToArray());

        Assert.Equal("WORD", extrahiert);
    }

    [Fact]
    public void GetCells_ReversedCoords_ReturnsWordBackwards()
    {
        var zufallszahl = new Random(1);
        var raster = new Grid();
        raster.PlaceWord("WORD", zufallszahl);
        raster.FillRandom(zufallszahl);

        var platziert = raster.PlacedWords.Single();

        int z1 = platziert.StartRow + 1;
        int sp1 = platziert.StartCol + 1;
        int z2 = z1 + platziert.DeltaRow * (platziert.Word.Length - 1);
        int sp2 = sp1 + platziert.DeltaCol * (platziert.Word.Length - 1);

        var zellen = raster.GetCells(z2, sp2, z1, sp1);
        string extrahiert = new string(zellen.Select(x => x.Letter).ToArray());

        Assert.Equal("DROW", extrahiert);
    }
}
