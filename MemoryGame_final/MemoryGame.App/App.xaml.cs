using System.IO;
using System.Windows;
using System.Windows.Threading;
using MemoryGame.Core.Services;

namespace MemoryGame.App;

public partial class App : Application
{
    /// <summary>Спільне сховище даних (%AppData%\MemoryGame).</summary>
    public static JsonStorage Storage { get; private set; } = null!;

    public static string DataFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MemoryGame");

    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnUnhandledException;
        try
        {
            Storage = new JsonStorage(DataFolder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Немає доступу до AppData — працюємо з тимчасовою папкою
            Storage = new JsonStorage(Path.Combine(Path.GetTempPath(), "MemoryGame"));
            MessageBox.Show("Не вдалося відкрити папку даних. Рекорди зберігатимуться тимчасово.\n" + ex.Message,
                "Знайди пару", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        base.OnStartup(e);
        MainWindow = new global::MemoryGame.App.MainWindow();
        MainWindow.Show();
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            File.AppendAllText(Path.Combine(DataFolder, "error.log"), $"{DateTime.Now:u} {e.Exception}\n\n");
        }
        catch (IOException) { }
        MessageBox.Show("Сталася непередбачена помилка:\n" + e.Exception.Message + "\n\nГра продовжить роботу.",
            "Знайди пару", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
