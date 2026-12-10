using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MemoryGame.Core.Models;
using MemoryGame.Core.Services;

namespace MemoryGame.App.Views;

/// <summary>Стартовий екран: ім'я гравця, вибір рівня, навігація.</summary>
public partial class StartView : UserControl
{
    private readonly MainWindow _main;
    private readonly AppSettings _settings;
    private readonly List<RadioButton> _radios = new();
    private Level? _selected;

    public StartView(MainWindow main)
    {
        InitializeComponent();
        _main = main;
        _settings = App.Storage.LoadSettings();

        var levels = App.Storage.LoadLevels();
        LevelList.ItemsSource = levels;
        NameBox.Text = _settings.LastPlayerName;
        Warning.Text = App.Storage.LastWarning ?? "";

        Loaded += (_, _) =>
        {
            NameBox.Focus();
            NameBox.SelectAll();
            Validate();
        };
    }

    private void Level_Loaded(object sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton rb || _radios.Contains(rb)) return;
        _radios.Add(rb);
        // відмічаємо рівень з минулої гри, а якщо його немає — перший у списку
        if (_selected == null && rb.Tag is Level level && level.Name == _settings.LastLevelName)
            rb.IsChecked = true;
        else if (_selected == null && _radios.Count == LevelList.Items.Count)
            _radios[0].IsChecked = true;
    }

    private bool Validate()
    {
        string? error = NameValidator.GetError(NameBox.Text);
        NameError.Text = NameBox.Text.Length == 0 && !NameBox.IsKeyboardFocused ? "" : error ?? "";
        bool ok = error == null && _selected != null;
        StartButton.IsEnabled = ok;
        return ok;
    }

    private void NameBox_TextChanged(object sender, TextChangedEventArgs e) => Validate();

    private void NameBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) Start_Click(sender, e);
    }

    private void Level_Checked(object sender, RoutedEventArgs e)
    {
        _selected = (sender as RadioButton)?.Tag as Level;
        Validate();
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        if (!Validate() || _selected == null)
        {
            NameError.Text = NameValidator.GetError(NameBox.Text) ?? "Оберіть рівень складності.";
            return;
        }
        string name = NameValidator.Normalize(NameBox.Text);
        _settings.LastPlayerName = name;
        _settings.LastLevelName = _selected.Name;
        try { App.Storage.SaveSettings(_settings); }
        catch (IOException ex) { Warning.Text = "Не вдалося зберегти налаштування: " + ex.Message; }
        _main.ShowGame(_selected, name);
    }

    private void Records_Click(object sender, RoutedEventArgs e) => _main.ShowRecords(_selected?.Name);

    private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
}
