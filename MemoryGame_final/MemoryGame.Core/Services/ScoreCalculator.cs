namespace MemoryGame.Core.Services;

/// <summary>Підрахунок очок за результатами гри.</summary>
public static class ScoreCalculator
{
    /// <summary>
    /// Очки = 100 за кожну пару, мінус штраф за зайві ходи та час.
    /// Ідеальна гра (ходів = пар) не має штрафу за ходи.
    /// </summary>
    public static int Calculate(int pairs, int moves, int seconds)
    {
        if (pairs <= 0) return 0;
        if (moves < pairs) throw new ArgumentOutOfRangeException(nameof(moves), "Ходів не може бути менше, ніж пар.");
        if (seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
        int extraMoves = moves - pairs;
        int score = pairs * 100 - extraMoves * 10 - seconds;
        return Math.Max(score, pairs * 10);
    }
}
