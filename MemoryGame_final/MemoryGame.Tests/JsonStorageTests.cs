using MemoryGame.Core.Models;
using MemoryGame.Core.Services;
using Xunit;

namespace MemoryGame.Tests;

public class JsonStorageTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "mg_test_" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
    }

    [Fact]
    public void Results_AreSavedAndSortedByScore()
    {
        var storage = new JsonStorage(_dir);
        storage.AddResult(new GameResult { PlayerName = "A", LevelName = "Легкий", Score = 300, Moves = 9 });
        storage.AddResult(new GameResult { PlayerName = "B", LevelName = "Легкий", Score = 500, Moves = 6 });

        var top = new JsonStorage(_dir).GetTop("Легкий");
        Assert.Equal(new[] { "B", "A" }, top.Select(r => r.PlayerName));
    }

    [Fact]
    public void Results_KeepOnlyTenPerLevel()
    {
        var storage = new JsonStorage(_dir);
        for (int i = 0; i < 15; i++)
            storage.AddResult(new GameResult { PlayerName = "P" + i, LevelName = "Легкий", Score = i * 10, Moves = 6 });
        var top = storage.GetTop("Легкий");
        Assert.Equal(JsonStorage.MaxRecordsPerLevel, top.Count);
        Assert.Equal(140, top[0].Score);
    }

    [Fact]
    public void CorruptedFile_IsBackedUpAndIgnored()
    {
        var storage = new JsonStorage(_dir);
        File.WriteAllText(storage.ResultsPath, "{ це не json");
        Assert.Empty(storage.LoadResults());
        Assert.NotNull(storage.LastWarning);
        Assert.True(File.Exists(storage.ResultsPath + ".bak"));
    }

    [Fact]
    public void Levels_DefaultFileIsCreated_InvalidLevelsSkipped()
    {
        var storage = new JsonStorage(_dir);
        Assert.Equal(4, storage.LoadLevels().Count);
        File.WriteAllText(storage.LevelsPath, "[{\"Name\":\"OK\",\"Rows\":2,\"Columns\":2},{\"Name\":\"Bad\",\"Rows\":3,\"Columns\":3}]");
        var levels = storage.LoadLevels();
        Assert.Single(levels);
        Assert.NotNull(storage.LastWarning);
    }

    [Fact]
    public void Settings_RoundTrip()
    {
        var storage = new JsonStorage(_dir);
        storage.SaveSettings(new AppSettings { LastPlayerName = "Олег", LastLevelName = "Складний" });
        var s = storage.LoadSettings();
        Assert.Equal("Олег", s.LastPlayerName);
        Assert.Equal("Складний", s.LastLevelName);
    }
}
