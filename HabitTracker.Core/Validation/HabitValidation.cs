using HabitTracker.Core.Catalogs;
using HabitTracker.Core.Models;

namespace HabitTracker.Core.Validation;

/// <summary>Чистая валидация ввода (ТЗ 6.4, 9.3).</summary>
public static class HabitValidation
{
    public const string NameEmpty = "Введите название привычки";
    public const string NameTooShort = "Название должно содержать не менее 3 символов";
    public const string NameTooLong = "Название не должно превышать 50 символов";
    public const string DescriptionTooLong = "Описание не должно превышать 200 символов";
    public const string IconInvalid = "Выберите иконку из списка";
    public const string ColorInvalid = "Выберите цвет из списка";
    public const string GoalInvalid = "Выберите цель из списка";

    public static readonly IReadOnlyList<int> AllowedGoalDays = new[] { 7, 14, 21, 30, 66, 100 };

    /// <summary>Обрезка пробелов + схлопывание повторных внутренних пробелов.</summary>
    public static string NormalizeName(string? name)
        => name is null ? string.Empty
            : string.Join(' ', name.Split(null as char[], StringSplitOptions.RemoveEmptyEntries));

    /// <summary>Словарь ошибок по полям; пустой — если всё корректно.</summary>
    public static IReadOnlyDictionary<string, string> Validate(NewHabit request)
    {
        var errors = new Dictionary<string, string>();
        string name = NormalizeName(request.Name);

        if (name.Length == 0) errors["Name"] = NameEmpty;
        else if (name.Length < 3) errors["Name"] = NameTooShort;
        else if (name.Length > 50) errors["Name"] = NameTooLong;

        if (request.Description.Length > 200) errors["Description"] = DescriptionTooLong;
        if (!HabitIcons.All.Any(o => o.Key == request.IconKey)) errors["IconKey"] = IconInvalid;
        if (!HabitColors.All.Any(o => o.Key == request.ColorKey)) errors["ColorKey"] = ColorInvalid;
        if (!AllowedGoalDays.Contains(request.GoalDays)) errors["GoalDays"] = GoalInvalid;

        return errors;
    }
}