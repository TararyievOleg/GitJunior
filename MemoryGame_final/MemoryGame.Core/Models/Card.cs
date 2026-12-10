namespace MemoryGame.Core.Models;

/// <summary>Одна картка ігрового поля.</summary>
public sealed class Card
{
    public Card(int id, int pairId, string symbol, string color)
    {
        Id = id;
        PairId = pairId;
        Symbol = symbol;
        Color = color;
    }

    /// <summary>Унікальний номер картки на полі.</summary>
    public int Id { get; }

    /// <summary>Номер пари: дві картки з однаковим PairId утворюють пару.</summary>
    public int PairId { get; }

    /// <summary>Символ на лицьовому боці.</summary>
    public string Symbol { get; }

    /// <summary>Колір символу у форматі #RRGGBB.</summary>
    public string Color { get; }

    /// <summary>Картка відкрита (видно символ).</summary>
    public bool IsFaceUp { get; internal set; }

    /// <summary>Пару для картки вже знайдено.</summary>
    public bool IsMatched { get; internal set; }
}
