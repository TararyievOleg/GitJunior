using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using MemoryGame.Core.Models;

namespace MemoryGame.Core.Services;

/// <summary>
/// Зберігання рекордів, налаштувань і рівнів у JSON-файлах.
/// Пошкоджений файл не зупиняє програму: його перейменовують у *.bak і створюють новий.
/// </summary>
public sealed class JsonStorage
{
    public const int MaxRecordsPerLevel = 10;

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
    };

    private readonly string _folder;

    public JsonStorage(string folder)
    {
        _folder = folder;
        Directory.CreateDirectory(_folder);
    }

    public string ResultsPath => Path.Combine(_folder, "results.json");
    public string SettingsPath => Path.Combine(_folder, "settings.json");
    public string LevelsPath => Path.Combine(_folder, "levels.json");

    /// <summary>Останнє попередження про проблему з файлами (для показу користувачу).</summary>
    public string? LastWarning { get; private set; }

    public static IReadOnlyList<Level> DefaultLevels { get; } = new[]
    {
        new Level { Name = "Легкий", Rows = 3, Columns = 4 },
        new Level { Name = "Середній", Rows = 4, Columns = 4 },
        new Level { Name = "Складний", Rows = 4, Columns = 6 },
        new Level { Name = "Експерт", Rows = 6, Columns = 6 },
    };

    // ---------- рівні ----------
    public List<Level> LoadLevels()
    {
        var levels = Load<List<Level>>(LevelsPath);
        if (levels == null || levels.Count == 0)
        {
            levels = DefaultLevels.Select(l => new Level { Name = l.Name, Rows = l.Rows, Columns = l.Columns }).ToList();
            Save(LevelsPath, levels);
            return levels;
        }
        var valid = levels.Where(l => LevelValidator.GetError(l) == null).ToList();
        if (valid.Count < levels.Count)
            LastWarning = $"У файлі рівнів пропущено некоректних записів: {levels.Count - valid.Count}.";
        return valid.Count > 0 ? valid : DefaultLevels.ToList();
    }

    // ---------- налаштування ----------
    public AppSettings LoadSettings() => Load<AppSettings>(SettingsPath) ?? new AppSettings();

    public void SaveSettings(AppSettings settings) => Save(SettingsPath, settings);

    // ---------- рекорди ----------
    public List<GameResult> LoadResults() => Load<List<GameResult>>(ResultsPath) ?? new List<GameResult>();

    /// <summary>Додає результат і залишає по 10 найкращих для кожного рівня.</summary>
    public void AddResult(GameResult result)
    {
        var all = LoadResults();
        all.Add(result);
        var trimmed = all
            .GroupBy(r => r.LevelName)
            .SelectMany(g => SortForTable(g).Take(MaxRecordsPerLevel))
            .ToList();
        Save(ResultsPath, trimmed);
    }

    public List<GameResult> GetTop(string levelName) =>
        SortForTable(LoadResults().Where(r => r.LevelName == levelName)).ToList();

    public void ClearResults() => Save(ResultsPath, new List<GameResult>());

    public static IEnumerable<GameResult> SortForTable(IEnumerable<GameResult> results) =>
        results.OrderByDescending(r => r.Score).ThenBy(r => r.Moves).ThenBy(r => r.Seconds);

    // ---------- допоміжні ----------
    private T? Load<T>(string path) where T : class
    {
        if (!File.Exists(path)) return null;
        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, Options);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            LastWarning = $"Файл «{Path.GetFileName(path)}» пошкоджено або недоступний. Створено новий.";
            TryBackup(path);
            return null;
        }
    }

    private void Save<T>(string path, T data)
    {
        string tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(data, Options));
        File.Move(tmp, path, overwrite: true);   // атомарна заміна: файл не буде напівзаписаним
    }

    private static void TryBackup(string path)
    {
        try { File.Move(path, path + ".bak", overwrite: true); }
        catch (IOException) { /* якщо не вдалося — просто перезапишемо пізніше */ }
    }
}
