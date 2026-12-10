using MemoryGame.Core.Models;
using MemoryGame.Core.Services;
using Xunit;

namespace MemoryGame.Tests;

public class GameEngineTests
{
    private static readonly Level Easy = new() { Name = "Тест", Rows = 3, Columns = 4 };

    private static GameEngine NewEngine(int seed = 1)
    {
        var engine = new GameEngine();
        engine.NewGame(Easy, new Random(seed));
        return engine;
    }

    [Theory]
    [InlineData(3, 4)]
    [InlineData(4, 4)]
    [InlineData(4, 6)]
    [InlineData(6, 6)]
    public void NewGame_CreatesTwoCardsForEveryPair(int rows, int cols)
    {
        var engine = new GameEngine();
        engine.NewGame(new Level { Name = "L", Rows = rows, Columns = cols });

        Assert.Equal(rows * cols, engine.Cards.Count);
        Assert.All(engine.Cards.GroupBy(c => c.PairId), g => Assert.Equal(2, g.Count()));
        Assert.All(engine.Cards, c => Assert.False(c.IsFaceUp));
    }

    [Fact]
    public void NewGame_ShufflesCards()
    {
        var a = NewEngine(1).Cards.Select(c => c.PairId);
        var b = NewEngine(2).Cards.Select(c => c.PairId);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Flip_SameCardTwice_IsIgnored()
    {
        var engine = NewEngine();
        Assert.Equal(FlipResult.FirstOpened, engine.Flip(0));
        Assert.Equal(FlipResult.Ignored, engine.Flip(0));
        Assert.Equal(0, engine.Moves);
    }

    [Fact]
    public void Flip_MatchingPair_CountsMoveAndPair()
    {
        var engine = NewEngine();
        var first = engine.Cards[0];
        var twin = engine.Cards.First(c => c.PairId == first.PairId && c.Id != first.Id);

        engine.Flip(first.Id);
        Assert.Equal(FlipResult.Match, engine.Flip(twin.Id));
        Assert.Equal(1, engine.Moves);
        Assert.Equal(1, engine.MatchedPairs);
        Assert.True(first.IsMatched && twin.IsMatched);
    }

    [Fact]
    public void Flip_Mismatch_LocksBoardUntilHidden()
    {
        var engine = NewEngine();
        var first = engine.Cards[0];
        var other = engine.Cards.First(c => c.PairId != first.PairId);

        engine.Flip(first.Id);
        Assert.Equal(FlipResult.Mismatch, engine.Flip(other.Id));
        Assert.True(engine.IsLocked);
        Assert.Equal(FlipResult.Ignored, engine.Flip(engine.Cards.First(c => !c.IsFaceUp).Id));

        engine.HideMismatched();
        Assert.False(engine.IsLocked);
        Assert.False(first.IsFaceUp || other.IsFaceUp);
    }

    [Fact]
    public void PerfectGame_FinishesWithMovesEqualToPairs()
    {
        var engine = NewEngine();
        foreach (var group in engine.Cards.GroupBy(c => c.PairId))
        {
            var pair = group.ToArray();
            engine.Flip(pair[0].Id);
            engine.Flip(pair[1].Id);
        }
        Assert.True(engine.IsFinished);
        Assert.Equal(Easy.PairCount, engine.Moves);
        Assert.Equal(FlipResult.Ignored, engine.Flip(0));
    }

    [Theory]
    [InlineData(3, 3)]   // непарна кількість
    [InlineData(1, 4)]   // замала сторона
    [InlineData(9, 4)]   // завелика сторона
    [InlineData(8, 8)]   // забагато пар
    public void NewGame_InvalidLevel_Throws(int rows, int cols)
    {
        var engine = new GameEngine();
        Assert.Throws<ArgumentException>(() => engine.NewGame(new Level { Name = "X", Rows = rows, Columns = cols }));
    }
}
