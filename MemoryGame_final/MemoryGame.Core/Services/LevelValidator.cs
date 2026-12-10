using MemoryGame.Core.Models;

namespace MemoryGame.Core.Services;

/// <summary>Перевірка коректності параметрів рівня.</summary>
public static class LevelValidator
{
    public const int MinSide = 2;
    public const int MaxSide = 8;

    /// <summary>Повертає текст помилки або null, якщо рівень коректний.</summary>
    public static string? GetError(Level? level)
    {
        if (level == null) return "Рівень не задано.";
        if (string.IsNullOrWhiteSpace(level.Name)) return "У рівня немає назви.";
        if (level.Rows < MinSide || level.Rows > MaxSide || level.Columns < MinSide || level.Columns > MaxSide)
            return $"Розмір поля має бути від {MinSide} до {MaxSide} клітинок по кожній стороні.";
        if (level.CardCount % 2 != 0) return "Кількість карток має бути парною.";
        if (level.PairCount > GameEngine.Symbols.Length)
            return $"Забагато пар: максимум {GameEngine.Symbols.Length}.";
        return null;
    }

    public static void Validate(Level level)
    {
        string? error = GetError(level);
        if (error != null) throw new ArgumentException(error, nameof(level));
    }
}
