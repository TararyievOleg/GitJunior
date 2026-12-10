using System.Windows;
using MemoryGame.Core.Models;

namespace MemoryGame.App.Views;

/// <summary>Діалог завершення гри з підсумками.</summary>
public partial class WinWindow : Window
{
    public enum Action { Menu, PlayAgain, Records }

    public Action Choice { get; private set; } = Action.Menu;

    public WinWindow(GameResult result, Level level, bool isRecord)
    {
        InitializeComponent();
        MovesText.Text = result.Moves.ToString();
        TimeText.Text = result.TimeText;
        ScoreText.Text = result.Score.ToString();
        LevelText.Text = $"{result.PlayerName} · рівень {level} · мінімум ходів: {level.PairCount}";
        if (isRecord) RecordText.Visibility = Visibility.Visible;
    }

    private void Again_Click(object sender, RoutedEventArgs e) { Choice = Action.PlayAgain; Close(); }
    private void Records_Click(object sender, RoutedEventArgs e) { Choice = Action.Records; Close(); }
    private void Menu_Click(object sender, RoutedEventArgs e) { Choice = Action.Menu; Close(); }
}
