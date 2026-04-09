using WordSearch.Console;
using WordSearch.Logic;

var motor = new GameEngine();

System.Console.WriteLine("=== Word Search ===");
System.Console.WriteLine("Find all hidden words in the 20x20 grid.");
System.Console.WriteLine("Enter coordinates as: row1 col1 row2 col2  (e.g. 3 5 3 12)");
System.Console.WriteLine();

while (!motor.IsComplete)
{
    Renderer.PrintGrid(motor.Grid, motor.FoundWords);
    Renderer.PrintRemainingWords(GameEngine.Words, motor.FoundWords);

    System.Console.Write("Your guess: ");
    string? eingabe = System.Console.ReadLine();

    if (eingabe is null)
        break; // EOF / piped input exhausted

    GuessResult ergebnis;

    if (!InputParser.TryParse(eingabe, out var koordinaten))
    {
        ergebnis = GuessResult.InvalidLine;
    }
    else
    {
        ergebnis = motor.SubmitGuess(koordinaten.r1, koordinaten.c1, koordinaten.r2, koordinaten.c2);
    }

    Renderer.PrintResult(ergebnis);
}

Renderer.PrintCompletion(motor.Attempts);
