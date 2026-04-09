using WordSearch.Logic;

namespace WordSearch.Console;

public static class Renderer
{
    private const ConsoleColor FoundColor = ConsoleColor.Green;
    private const ConsoleColor LabelColor = ConsoleColor.DarkGray;

    public static void PrintGrid(Grid raster, IReadOnlySet<string> gefundeneWoerter)
    {
        // Build a lookup of which 0-based cells belong to found words
        var gefundeneZellen = new HashSet<(int r, int c)>();
        foreach (var platziert in raster.PlacedWords)
        {
            if (gefundeneWoerter.Contains(platziert.Word))
            {
                for (int i = 0; i < platziert.Word.Length; i++)
                    gefundeneZellen.Add((platziert.StartRow + platziert.DeltaRow * i,
                                    platziert.StartCol + platziert.DeltaCol * i));
            }
        }

        // Column header
        WriteColored("     ", LabelColor);
        for (int s = 1; s <= Grid.Size; s++)
            WriteColored($"{s,3}", LabelColor);
        System.Console.WriteLine();

        // Separator line
        WriteColored("     " + new string('-', Grid.Size * 3), LabelColor);
        System.Console.WriteLine();

        // Rows
        for (int z = 1; z <= Grid.Size; z++)
        {
            WriteColored($"{z,3} |", LabelColor);
            for (int s = 1; s <= Grid.Size; s++)
            {
                char buchstabe = raster.GetLetter(z, s);
                bool istGefunden = gefundeneZellen.Contains((z - 1, s - 1));
                ConsoleColor farbe = istGefunden ? FoundColor : ConsoleColor.White;
                WriteColored($"  {buchstabe}", farbe);
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();
    }

    public static void PrintRemainingWords(IReadOnlyList<string> alle, IReadOnlySet<string> gefunden)
    {
        System.Console.WriteLine("Words to find:");
        foreach (var wort in alle)
        {
            if (gefunden.Contains(wort))
                WriteColored($"  [x] {wort}", ConsoleColor.DarkGray);
            else
                WriteColored($"  [ ] {wort}", ConsoleColor.Yellow);
            System.Console.WriteLine();
        }
        System.Console.WriteLine();
    }

    public static void PrintResult(GuessResult ergebnis)
    {
        switch (ergebnis)
        {
            case GuessResult.Correct:
                WriteColored("Correct! Word found!", ConsoleColor.Green);
                break;
            case GuessResult.AlreadyFound:
                WriteColored("That word was already found.", ConsoleColor.DarkYellow);
                break;
            case GuessResult.NotAWord:
                WriteColored("Incorrect. No hidden word there.", ConsoleColor.Red);
                break;
            case GuessResult.InvalidLine:
                WriteColored("Invalid input. Coordinates must be inside the grid and form a straight line.", ConsoleColor.Red);
                break;
        }
        System.Console.WriteLine();
    }

    public static void PrintCompletion(int versuche)
    {
        System.Console.WriteLine();
        WriteColored("Congratulations! You found all the words!", ConsoleColor.Cyan);
        System.Console.WriteLine();
        WriteColored($"Total attempts: {versuche}", ConsoleColor.Cyan);
        System.Console.WriteLine();
    }

    private static void WriteColored(string text, ConsoleColor farbe)
    {
        ConsoleColor vorherige = System.Console.ForegroundColor;
        System.Console.ForegroundColor = farbe;
        System.Console.Write(text);
        System.Console.ForegroundColor = vorherige;
    }
}
