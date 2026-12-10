using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using MemoryGame.App.Controls;
using MemoryGame.Core.Models;
using MemoryGame.Core.Services;

namespace MemoryGame.App.Views;

/// <summary>Екран гри: поле карток, таймер, лічильники.</summary>
public partial class GameView : UserControl
{
    private const int CardSize = 110;

    private readonly MainWindow _main;
    private readonly Level _level;
    private readonly string _player;
    private readonly AppSettings _settings;
    private readonly GameEngine _engine = new();
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly Dictionary<int, CardControl> _controls = new();
    private int _seconds;
    private bool _busy;   // триває анімація — нові кліки ігноруються

    public GameView(MainWindow main, Level level, string player)
    {
        InitializeComponent();
        _main = main;
        _level = level;
        _player = player;
        _settings = App.Storage.LoadSettings();
        _timer.Tick += (_, _) => { _seconds++; UpdateStats(); };
        Unloaded += (_, _) => _timer.Stop();
        StartNewGame();
    }

    /// <summary>Генерує поле заданої розмірності та скидає лічильники.</summary>
    private void StartNewGame()
    {
        _timer.Stop();
        _seconds = 0;
        _busy = false;
        _engine.NewGame(_level);

        Board.Children.Clear();
        _controls.Clear();
        Board.Rows = _level.Rows;
        Board.Columns = _level.Columns;
        foreach (Card card in _engine.Cards)
        {
            var control = new CardControl(card, _settings.FlipAnimationMs) { Width = CardSize, Height = CardSize };
            control.MouseLeftButtonUp += Card_Click;
            _controls[card.Id] = control;
            Board.Children.Add(control);
        }

        PlayerText.Text = _player;
        LevelText.Text = $"Рівень: {_level}";
        UpdateStats();
    }

    private void UpdateStats()
    {
        TimeText.Text = TimeSpan.FromSeconds(_seconds).ToString(@"mm\:ss");
        MovesText.Text = _engine.Moves.ToString();
        PairsText.Text = $"{_engine.MatchedPairs} / {_level.PairCount}";
    }

    private async void Card_Click(object sender, MouseButtonEventArgs e)
    {
        if (_busy || sender is not CardControl control) return;

        FlipResult result = _engine.Flip(control.Card.Id);
        if (result == FlipResult.Ignored) return;

        if (!_timer.IsEnabled && !_engine.IsFinished) _timer.Start();   // таймер стартує з першого кліку
        _busy = true;
        try
        {
            await control.FlipAsync(showFront: true);

            switch (result)
            {
                case FlipResult.Match:
                    foreach (var c in _engine.Cards.Where(c => c.PairId == control.Card.PairId))
                        _controls[c.Id].MarkMatched();
                    break;

                case FlipResult.Mismatch:
                    UpdateStats();
                    await Task.Delay(_settings.MismatchDelayMs);
                    if (_engine.HideMismatched() is { } pair)
                        await Task.WhenAll(_controls[pair.first.Id].FlipAsync(false), _controls[pair.second.Id].FlipAsync(false));
                    break;
            }
        }
        finally
        {
            _busy = false;
        }

        UpdateStats();
        if (_engine.IsFinished) FinishGame();
    }

    private void FinishGame()
    {
        _timer.Stop();
        var result = new GameResult
        {
            PlayerName = _player,
            LevelName = _level.Name,
            Moves = _engine.Moves,
            Seconds = _seconds,
            Score = ScoreCalculator.Calculate(_level.PairCount, _engine.Moves, _seconds),
            PlayedAt = DateTime.Now,
        };

        bool isRecord;
        try
        {
            var top = App.Storage.GetTop(_level.Name);
            isRecord = top.Count == 0 || result.Score > top[0].Score;
            App.Storage.AddResult(result);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            isRecord = false;
            MessageBox.Show("Результат не вдалося зберегти: " + ex.Message, "Знайди пару",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        var dialog = new WinWindow(result, _level, isRecord) { Owner = Window.GetWindow(this) };
        dialog.ShowDialog();
        switch (dialog.Choice)
        {
            case WinWindow.Action.PlayAgain: StartNewGame(); break;
            case WinWindow.Action.Records: _main.ShowRecords(_level.Name); break;
            default: _main.ShowStart(); break;
        }
    }

    private void NewGame_Click(object sender, RoutedEventArgs e)
    {
        if (_engine.IsStarted && !_engine.IsFinished &&
            MessageBox.Show("Почати нову гру? Поточний прогрес буде втрачено.", "Знайди пару",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        StartNewGame();
    }

    private void Menu_Click(object sender, RoutedEventArgs e)
    {
        if (_engine.IsStarted && !_engine.IsFinished &&
            MessageBox.Show("Вийти в меню? Поточну гру не буде збережено.", "Знайди пару",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        _timer.Stop();
        _main.ShowStart();
    }
}
