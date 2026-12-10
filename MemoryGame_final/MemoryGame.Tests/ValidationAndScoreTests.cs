using MemoryGame.Core.Services;
using Xunit;

namespace MemoryGame.Tests;

public class ValidationAndScoreTests
{
    [Theory]
    [InlineData("Олег")]
    [InlineData("Player_1")]
    [InlineData("Анна-Марія")]
    public void ValidNames_Pass(string name) => Assert.Null(NameValidator.GetError(name));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A")]
    [InlineData("ДужеДовгеІмʼяГравцяБільше20")]
    [InlineData("Олег<script>")]
    public void InvalidNames_Fail(string name) => Assert.NotNull(NameValidator.GetError(name));

    [Fact]
    public void Normalize_TrimsAndCollapsesSpaces() => Assert.Equal("Олег Т", NameValidator.Normalize("  Олег   Т "));

    [Fact]
    public void Score_PerfectGameIsHighest()
    {
        int perfect = ScoreCalculator.Calculate(8, 8, 30);
        int worse = ScoreCalculator.Calculate(8, 14, 30);
        Assert.True(perfect > worse);
        Assert.Equal(770, perfect);
    }

    [Fact]
    public void Score_NeverBelowMinimum() => Assert.Equal(80, ScoreCalculator.Calculate(8, 200, 9999));

    [Fact]
    public void Score_MovesLessThanPairs_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreCalculator.Calculate(8, 5, 10));
}
