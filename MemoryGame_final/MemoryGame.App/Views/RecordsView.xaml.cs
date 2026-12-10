using System.IO;
using System.Windows;
using System.Windows.Controls;
using MemoryGame.Core.Models;

namespace MemoryGame.App.Views;

/// <summary>Таблиця рекордів з фільтром за рівнем.</summary>
public partial class RecordsView : UserControl
{
    private readonly MainWindow _main;

    public sealed record Row(int Place, GameResult Result);

    public RecordsView(MainWindow main, string? levelName)
    {
        InitializeComponent();
        _main = main;
        var levels = App.Storage.LoadLevels();
        LevelBox.ItemsSource = levels;
        LevelBox.SelectedItem = levels.FirstOrDefault(l => l.Name == levelName) ?? levels.FirstOrDefault();
    }

    private void Reload()
    {
        if (LevelBox.SelectedItem is not Level level) return;
        var rows = App.Storage.GetTop(level.Name).Select((r, i) => new Row(i + 1, r)).ToList();
        RecordsGrid.ItemsSource = rows;
        EmptyText.Visibility = rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void LevelBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => Reload();

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Видалити всі результати з таблиці рекордів?", "Знайди пару",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        try { App.Storage.ClearResults(); }
        catch (IOException ex) { MessageBox.Show("Не вдалося очистити: " + ex.Message); }
        Reload();
    }

    private void Back_Click(object sender, RoutedEventArgs e) => _main.ShowStart();
}
