using System.Text.RegularExpressions;

namespace MemoryGame.Core.Services;

/// <summary>Перевірка імені гравця для таблиці рекордів.</summary>
public static class NameValidator
{
    public const int MinLength = 2;
    public const int MaxLength = 20;
    private static readonly Regex Allowed = new(@"^[\p{L}\p{Nd} _\-'’]+$");

    /// <summary>Повертає текст помилки або null, якщо ім'я коректне.</summary>
    public static string? GetError(string? name)
    {
        string value = (name ?? "").Trim();
        if (value.Length == 0) return "Введіть ім’я гравця.";
        if (value.Length < MinLength) return $"Ім’я має містити щонайменше {MinLength} символи.";
        if (value.Length > MaxLength) return $"Ім’я має бути не довшим за {MaxLength} символів.";
        if (!Allowed.IsMatch(value)) return "Дозволені лише літери, цифри, пробіл, дефіс і підкреслення.";
        return null;
    }

    public static string Normalize(string name) => Regex.Replace(name.Trim(), @"\s+", " ");
}
