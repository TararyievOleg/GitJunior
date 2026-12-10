namespace MemoryGame.Core.Models;

/// <summary>Результат завершеної гри для таблиці рекордів.</summary>
public sealed class GameResult
{
    public string PlayerName { get; set; } = "";
    public string LevelName { get; set; } = "";
    public int Moves { get; set; }
    public int Seconds { get; set; }
    public int Score { get; set; }
    public DateTime PlayedAt { get; set; }

    /// <summary>Час у форматі хв:сек для відображення.</summary>
    public string TimeText => TimeSpan.FromSeconds(Seconds).ToString(@"mm\:ss");
}
