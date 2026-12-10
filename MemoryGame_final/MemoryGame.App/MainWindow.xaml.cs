using System.Windows;
using MemoryGame.App.Views;
using MemoryGame.Core.Models;

namespace MemoryGame.App;

/// <summary>Головне вікно: перемикає екрани (меню, гра, рекорди).</summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowStart();
    }

    public void ShowStart() => Host.Content = new StartView(this);

    public void ShowGame(Level level, string playerName) => Host.Content = new GameView(this, level, playerName);

    public void ShowRecords(string? levelName = null) => Host.Content = new RecordsView(this, levelName);
}
