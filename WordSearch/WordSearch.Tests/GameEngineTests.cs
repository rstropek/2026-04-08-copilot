using WordSearch.Logic;

namespace WordSearch.Tests;

public class GameEngineTests
{
    /// <summary>Helper: uses a known seed so the grid is reproducible.</summary>
    private static GameEngine MakeEngine(int keim = 42) => new(new Random(keim));

    [Fact]
    public void Constructor_PlacesAllWords()
    {
        var motor = MakeEngine();
        Assert.Equal(GameEngine.Words.Count, motor.Grid.PlacedWords.Count);
    }

    [Fact]
    public void SubmitGuess_InvalidLine_DoesNotCountAttempt()
    {
        var motor = MakeEngine();
        // (0,0) is out of the [1..20] range
        var ergebnis = motor.SubmitGuess(0, 0, 0, 5);
        Assert.Equal(GuessResult.InvalidLine, ergebnis);
        Assert.Equal(0, motor.Attempts);
    }

    [Fact]
    public void SubmitGuess_CorrectWord_ReturnsCorrectAndIncrementsAttempts()
    {
        var motor = MakeEngine();
        var platziert = motor.Grid.PlacedWords[0];

        int z1 = platziert.StartRow + 1;
        int sp1 = platziert.StartCol + 1;
        int z2 = z1 + platziert.DeltaRow * (platziert.Word.Length - 1);
        int sp2 = sp1 + platziert.DeltaCol * (platziert.Word.Length - 1);

        var ergebnis = motor.SubmitGuess(z1, sp1, z2, sp2);
        Assert.Equal(GuessResult.Correct, ergebnis);
        Assert.Equal(1, motor.Attempts);
        Assert.Contains(platziert.Word, motor.FoundWords);
    }

    [Fact]
    public void SubmitGuess_AlreadyFound_ReturnsAlreadyFound()
    {
        var motor = MakeEngine();
        var platziert = motor.Grid.PlacedWords[0];

        int z1 = platziert.StartRow + 1;
        int sp1 = platziert.StartCol + 1;
        int z2 = z1 + platziert.DeltaRow * (platziert.Word.Length - 1);
        int sp2 = sp1 + platziert.DeltaCol * (platziert.Word.Length - 1);

        motor.SubmitGuess(z1, sp1, z2, sp2); // first time: correct
        var ergebnis = motor.SubmitGuess(z1, sp1, z2, sp2); // second time: already found
        Assert.Equal(GuessResult.AlreadyFound, ergebnis);
        Assert.Equal(2, motor.Attempts);
    }

    [Fact]
    public void SubmitGuess_WrongArea_ReturnsNotAWord()
    {
        var motor = MakeEngine();
        // Pick a valid line that almost certainly contains only random fill letters
        // by choosing a very short single-column span far from any placed word start.
        // We brute-force a safe region: full row 10 col 1..2 — just need it to not match a word.
        GuessResult ergebnis = GuessResult.Correct;
        for (int sp = 1; sp <= Grid.Size - 1 && ergebnis != GuessResult.NotAWord; sp++)
        {
            ergebnis = motor.SubmitGuess(10, sp, 10, sp + 1);
        }
        Assert.Equal(GuessResult.NotAWord, ergebnis);
    }

    [Fact]
    public void IsComplete_FalseUntilAllWordsFound()
    {
        var motor = MakeEngine();
        Assert.False(motor.IsComplete);

        foreach (var platziert in motor.Grid.PlacedWords)
        {
            int z1 = platziert.StartRow + 1;
            int sp1 = platziert.StartCol + 1;
            int z2 = z1 + platziert.DeltaRow * (platziert.Word.Length - 1);
            int sp2 = sp1 + platziert.DeltaCol * (platziert.Word.Length - 1);
            motor.SubmitGuess(z1, sp1, z2, sp2);
        }

        Assert.True(motor.IsComplete);
    }

    [Fact]
    public void SubmitGuess_WordEnteredBackwards_IsCorrect()
    {
        var motor = MakeEngine();
        var platziert = motor.Grid.PlacedWords[0];

        // Provide coordinates in reverse order
        int z2 = platziert.StartRow + 1;
        int sp2 = platziert.StartCol + 1;
        int z1 = z2 + platziert.DeltaRow * (platziert.Word.Length - 1);
        int sp1 = sp2 + platziert.DeltaCol * (platziert.Word.Length - 1);

        var ergebnis = motor.SubmitGuess(z1, sp1, z2, sp2);
        Assert.Equal(GuessResult.Correct, ergebnis);
    }
}
