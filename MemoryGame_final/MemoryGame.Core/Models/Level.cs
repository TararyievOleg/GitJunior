namespace MemoryGame.Core.Models;

/// <summary>Рівень складності: розмір ігрового поля.</summary>
public sealed class Level
{
    public string Name { get; set; } = "";
    public int Rows { get; set; }
    public int Columns { get; set; }

    /// <summary>Кількість карток на полі.</summary>
    public int CardCount => Rows * Columns;

    /// <summary>Кількість пар.</summary>
    public int PairCount => CardCount / 2;

    public override string ToString() => $"{Name} ({Rows}×{Columns})";
}
