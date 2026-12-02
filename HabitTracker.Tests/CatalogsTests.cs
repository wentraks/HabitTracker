using HabitTracker.Core.Catalogs;
using Xunit;

namespace HabitTracker.Tests;

public class CatalogsTests
{
    [Fact]
    public void GetGlyph_UnknownKey_ReturnsDefault()
        => Assert.Equal(HabitIcons.GetGlyph(HabitIcons.Default), HabitIcons.GetGlyph("nope"));

    [Fact]
    public void GetHex_UnknownKey_ReturnsDefault()
        => Assert.Equal(HabitColors.GetHex(HabitColors.Default), HabitColors.GetHex("nope"));

    [Fact]
    public void GetGlyph_KnownKey()
        => Assert.Equal("💧", HabitIcons.GetGlyph("water"));

    [Fact]
    public void GetHex_KnownKey()
        => Assert.Equal("#16A34A", HabitColors.GetHex("green"));
}