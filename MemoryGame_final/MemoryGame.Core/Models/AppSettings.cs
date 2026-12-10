namespace MemoryGame.Core.Models;

/// <summary>Налаштування застосунку, що зберігаються між запусками.</summary>
public sealed class AppSettings
{
    public string LastPlayerName { get; set; } = "";
    public string LastLevelName { get; set; } = "Легкий";

    /// <summary>Скільки мілісекунд показувати дві різні картки перед тим, як закрити їх.</summary>
    public int MismatchDelayMs { get; set; } = 800;

    /// <summary>Тривалість анімації перевертання картки (мс).</summary>
    public int FlipAnimationMs { get; set; } = 180;
}
