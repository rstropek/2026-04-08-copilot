using WordSearch.Logic;

namespace WordSearch.Tests;

public class InputParserTests
{
    [Theory]
    [InlineData("1 1 1 10", 1, 1, 1, 10)]
    [InlineData("5 3 15 3", 5, 3, 15, 3)]
    [InlineData("1 1 20 20", 1, 1, 20, 20)]
    [InlineData("  3   7  3  14  ", 3, 7, 3, 14)] // extra whitespace
    public void TryParse_ValidInput_ReturnsTrue(string eingabe, int z1, int sp1, int z2, int sp2)
    {
        bool erfolg = InputParser.TryParse(eingabe, out var koordinaten);
        Assert.True(erfolg);
        Assert.Equal((z1, sp1, z2, sp2), koordinaten);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1 1 1")]          // only 3 numbers
    [InlineData("1 1 1 1 1")]      // 5 numbers
    [InlineData("a 1 1 1")]        // non-numeric
    [InlineData("1,1,1,1")]        // wrong separator
    public void TryParse_InvalidInput_ReturnsFalse(string eingabe)
    {
        bool erfolg = InputParser.TryParse(eingabe, out _);
        Assert.False(erfolg);
    }

    [Theory]
    [InlineData(1, 1, 1, 10)]    // horizontal
    [InlineData(1, 1, 10, 1)]    // vertical
    [InlineData(1, 1, 10, 10)]   // diagonal
    [InlineData(1, 10, 10, 1)]   // anti-diagonal
    [InlineData(20, 20, 1, 1)]   // diagonal backwards
    public void IsValidLine_ValidLines_ReturnsTrue(int z1, int sp1, int z2, int sp2)
    {
        Assert.True(InputParser.IsValidLine(z1, sp1, z2, sp2));
    }

    [Theory]
    [InlineData(0, 1, 1, 10)]    // row out of range (low)
    [InlineData(1, 1, 21, 10)]   // row out of range (high)
    [InlineData(1, 0, 1, 10)]    // col out of range (low)
    [InlineData(1, 1, 1, 21)]    // col out of range (high)
    [InlineData(1, 1, 1, 1)]     // single cell
    [InlineData(1, 1, 3, 5)]     // not a straight line
    public void IsValidLine_InvalidLines_ReturnsFalse(int z1, int sp1, int z2, int sp2)
    {
        Assert.False(InputParser.IsValidLine(z1, sp1, z2, sp2));
    }
}
