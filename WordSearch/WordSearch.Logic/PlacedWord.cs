namespace WordSearch.Logic;

/// <summary>
/// Represents a word that has been successfully placed in the grid.
/// All coordinates are 0-based internally.
/// </summary>
public record PlacedWord(string Word, int StartRow, int StartCol, int DeltaRow, int DeltaCol);
