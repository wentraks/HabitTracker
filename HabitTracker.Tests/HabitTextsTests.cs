using HabitTracker.Core.Texts;
using Xunit;

namespace HabitTracker.Tests;

public class HabitTextsTests
{
    [Theory]
    [InlineData(0, "дней")]
    [InlineData(1, "день")]
    [InlineData(2, "дня")]
    [InlineData(4, "дня")]
    [InlineData(5, "дней")]
    [InlineData(11, "дней")]
    [InlineData(12, "дней")]
    [InlineData(14, "дней")]
    [InlineData(21, "день")]
    [InlineData(22, "дня")]
    [InlineData(25, "дней")]
    [InlineData(101, "день")]
    [InlineData(111, "дней")]
    public void DaysText_Declension(int n, string expected)
        => Assert.Equal(expected, HabitTexts.DaysText(n));

    [Fact]
    public void StreakText_Formats()
        => Assert.Equal("Серия: 7 дней", HabitTexts.StreakText(7));

    [Fact]
    public void ProgressText_Formats()
        => Assert.Equal("7 из 21 дн.", HabitTexts.ProgressText(7, 21));
}