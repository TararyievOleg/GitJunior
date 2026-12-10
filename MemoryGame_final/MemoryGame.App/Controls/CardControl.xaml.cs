using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MemoryGame.Core.Models;

namespace MemoryGame.App.Controls;

/// <summary>Візуальна картка з анімацією перевертання.</summary>
public partial class CardControl : UserControl
{
    private readonly int _animationMs;

    public CardControl(Card card, int animationMs)
    {
        InitializeComponent();
        Card = card;
        _animationMs = animationMs;
        SymbolText.Text = card.Symbol;
        SymbolText.Foreground = (Brush)new BrushConverter().ConvertFromString(card.Color)!;
        AutomationProperties.SetName(this, $"Картка {card.Id + 1}");
    }

    public Card Card { get; }

    /// <summary>
    /// Анімація перевертання: картка «стискається» по горизонталі до нуля,
    /// змінюється видимий бік, а потім картка «розгортається» назад.
    /// </summary>
    public Task FlipAsync(bool showFront)
    {
        var tcs = new TaskCompletionSource();
        var half = TimeSpan.FromMilliseconds(Math.Max(_animationMs / 2, 1));
        var shrink = new DoubleAnimation(1, 0, half) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } };
        shrink.Completed += (_, _) =>
        {
            Front.Visibility = showFront ? Visibility.Visible : Visibility.Collapsed;
            Back.Visibility = showFront ? Visibility.Collapsed : Visibility.Visible;
            var grow = new DoubleAnimation(0, 1, half) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
            grow.Completed += (_, _) => tcs.TrySetResult();
            Scale.BeginAnimation(ScaleTransform.ScaleXProperty, grow);
        };
        Scale.BeginAnimation(ScaleTransform.ScaleXProperty, shrink);
        return tcs.Task;
    }

    /// <summary>Підсвічує відгадану пару і робить картку неактивною.</summary>
    public void MarkMatched()
    {
        Front.BorderThickness = new Thickness(4);
        Front.Background = new SolidColorBrush(Color.FromRgb(0xFF, 0xF8, 0xE1));
        Cursor = System.Windows.Input.Cursors.Arrow;
        var pulse = new DoubleAnimation(1, 1.08, TimeSpan.FromMilliseconds(140)) { AutoReverse = true };
        Scale.BeginAnimation(ScaleTransform.ScaleYProperty, pulse);
    }
}
