using HabitTracker.Core.Models;
using HabitTracker.Core.Validation;
using Xunit;

namespace HabitTracker.Tests;

public class HabitValidationTests
{
    private static NewHabit Req(string name, string desc = "", string icon = "book", string color = "blue", int goal = 21)
        => new(name, desc, icon, color, goal);

    [Theory]
    [InlineData("", HabitValidation.NameEmpty)]
    [InlineData("   ", HabitValidation.NameEmpty)]
    [InlineData("ab", HabitValidation.NameTooShort)]
    [InlineData("abc", null)]
    [InlineData("  a   b  ", null)] // схлопывание → "a b" (3)
    public void Name_Boundaries(string name, string? expected)
    {
        var errors = HabitValidation.Validate(Req(name));
        if (expected is null) Assert.False(errors.ContainsKey("Name"));
        else Assert.Equal(expected, errors["Name"]);
    }

    [Fact]
    public void Name_50_Ok_51_TooLong()
    {
        Assert.False(HabitValidation.Validate(Req(new string('a', 50))).ContainsKey("Name"));
        Assert.Equal(HabitValidation.NameTooLong, HabitValidation.Validate(Req(new string('a', 51)))["Name"]);
    }

    [Fact]
    public void NormalizeName_CollapsesWhitespace()
        => Assert.Equal("пить воду", HabitValidation.NormalizeName("  пить   воду  "));

    [Fact]
    public void Description_200_Ok_201_TooLong()
    {
        Assert.False(HabitValidation.Validate(Req("abc", new string('d', 200))).ContainsKey("Description"));
        Assert.Equal(HabitValidation.DescriptionTooLong,
            HabitValidation.Validate(Req("abc", new string('d', 201)))["Description"]);
    }

    [Fact]
    public void UnknownKeys_AndGoal_Error()
    {
        var errors = HabitValidation.Validate(Req("abc", icon: "nope", color: "nope", goal: 5));
        Assert.Equal(HabitValidation.IconInvalid, errors["IconKey"]);
        Assert.Equal(HabitValidation.ColorInvalid, errors["ColorKey"]);
        Assert.Equal(HabitValidation.GoalInvalid, errors["GoalDays"]);
    }
}