using MemoryGame.Core.Models;

namespace MemoryGame.Core.Services;

/// <summary>Результат спроби відкрити картку.</summary>
public enum FlipResult
{
    /// <summary>Хід неможливий (картка вже відкрита, відгадана або поле заблоковано).</summary>
    Ignored,
    /// <summary>Відкрито першу картку ходу.</summary>
    FirstOpened,
    /// <summary>Друга картка збіглася з першою — пару знайдено.</summary>
    Match,
    /// <summary>Друга картка не збіглася — обидві треба закрити.</summary>
    Mismatch,
}

/// <summary>
/// Логіка гри «Знайди пару» без прив'язки до інтерфейсу.
/// Хід = відкриття двох карток.
/// </summary>
public sealed class GameEngine
{
    public static readonly string[] Symbols =
    {
        "★", "♥", "♦", "♣", "♠", "☀", "☂", "☎", "✈", "⚓", "♫", "✿",
        "☘", "⚽", "♛", "☕", "⌛", "✂", "☯", "⚡", "❄", "☾", "✉", "⚑",
    };

    public static readonly string[] Colors =
    {
        "#C62828", "#AD1457", "#6A1B9A", "#283593", "#1565C0", "#00838F",
        "#2E7D32", "#9E9D24", "#EF6C00", "#4E342E", "#37474F", "#D84315",
    };

    private readonly List<Card> _cards = new();
    private Card? _first;
    private Card? _second;

    public IReadOnlyList<Card> Cards => _cards;
    public Level? Level { get; private set; }
    public int Moves { get; private set; }
    public int MatchedPairs { get; private set; }
    public bool IsStarted { get; private set; }

    /// <summary>Поле заблоковано: відкрито дві різні картки, які ще не закриті.</summary>
    public bool IsLocked => _second != null;

    public bool IsFinished => Level != null && MatchedPairs == Level.PairCount;

    /// <summary>Генерує нове поле заданого рівня і перемішує картки.</summary>
    public void NewGame(Level level, Random? random = null)
    {
        LevelValidator.Validate(level);
        random ??= Random.Shared;

        Level = level;
        _cards.Clear();
        _first = _second = null;
        Moves = 0;
        MatchedPairs = 0;
        IsStarted = false;

        var temp = new List<Card>(level.CardCount);
        for (int pair = 0; pair < level.PairCount; pair++)
        {
            string symbol = Symbols[pair];
            string color = Colors[pair % Colors.Length];
            temp.Add(new Card(0, pair, symbol, color));
            temp.Add(new Card(0, pair, symbol, color));
        }

        // Перемішування Фішера — Єйтса
        for (int i = temp.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (temp[i], temp[j]) = (temp[j], temp[i]);
        }

        for (int i = 0; i < temp.Count; i++)
            _cards.Add(new Card(i, temp[i].PairId, temp[i].Symbol, temp[i].Color));
    }

    /// <summary>Спроба відкрити картку з номером <paramref name="cardId"/>.</summary>
    public FlipResult Flip(int cardId)
    {
        if (Level == null || IsLocked || IsFinished) return FlipResult.Ignored;
        if (cardId < 0 || cardId >= _cards.Count) return FlipResult.Ignored;

        Card card = _cards[cardId];
        if (card.IsFaceUp || card.IsMatched) return FlipResult.Ignored;

        IsStarted = true;
        card.IsFaceUp = true;

        if (_first == null)
        {
            _first = card;
            return FlipResult.FirstOpened;
        }

        Moves++;
        if (_first.PairId == card.PairId)
        {
            _first.IsMatched = card.IsMatched = true;
            MatchedPairs++;
            _first = null;
            return FlipResult.Match;
        }

        _second = card;
        return FlipResult.Mismatch;
    }

    /// <summary>Закриває дві невідгадані картки після показу та знімає блокування.</summary>
    public (Card first, Card second)? HideMismatched()
    {
        if (_first == null || _second == null) return null;
        var pair = (_first, _second);
        _first.IsFaceUp = false;
        _second.IsFaceUp = false;
        _first = _second = null;
        return pair;
    }
}
