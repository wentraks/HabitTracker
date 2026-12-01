namespace HabitTracker.Core.Catalogs;

/// <summary>
/// Справочник цветов (ТЗ 5.2). В БД — ключ, не HEX.
/// Преобразование hex → Color выполняется в приложении (конвертер), не здесь:
/// Color — тип MAUI, а Core от MAUI не зависит.
/// </summary>
public static class HabitColors
{
    public const string Default = "blue";

    /// <summary>Все варианты: ключ, цвет #RRGGBB, название для Picker.</summary>
    public static readonly IReadOnlyList<(string Key, string Hex, string Title)> All = new[]
    {
        ("blue",   "#2563EB", "Синий"),
        ("green",  "#16A34A", "Зелёный"),
        ("orange", "#EA580C", "Оранжевый"),
        ("red",    "#DC2626", "Красный"),
        ("purple", "#7C3AED", "Фиолетовый"),
        ("teal",   "#0D9488", "Бирюзовый"),
        ("pink",   "#DB2777", "Розовый"),
        ("gray",   "#475569", "Серый"),
    };

    /// <summary>
    /// HEX-цвет по ключу. Неизвестный ключ → значение по умолчанию.
    /// </summary>
    public static string GetHex(string key)
    {
        string defaultHex = All[0].Hex;

        foreach (var option in All)
        {
            if (option.Key == Default)
                defaultHex = option.Hex;

            if (option.Key == key)
                return option.Hex;
        }

        // Ключ не найден — возвращаем цвет по умолчанию.
        return defaultHex;
    }
}