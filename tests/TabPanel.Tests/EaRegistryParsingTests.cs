using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public sealed class EaRegistryParsingTests
{
    [Fact]
    public void ParsesEaGameFromCustomInstallDirectory()
    {
        var game = Games.ParseEaRegistryGame("123456", "Example EA Game", @"E:\My Games\EA\Example", null);

        Assert.NotNull(game);
        Assert.Equal("ea:123456", game.Id);
        Assert.Equal("Example EA Game", game.Name);
        Assert.Equal("ea", game.Src);
        Assert.Equal(@"E:\My Games\EA\Example", game.WorkDir);
        Assert.Equal(@"E:\My Games\EA\Example", game.InstallPath);
        Assert.Equal("origin2://game/launch?offerIds=123456", game.LaunchUri);
    }

    [Fact]
    public void UsesExplicitExecutableForNonNumericEaRegistryEntries()
    {
        var game = Games.ParseEaRegistryGame("MyGame", "My Game", @"D:\Games\MyGame", @"bin\MyGame.exe");

        Assert.NotNull(game);
        Assert.Equal(Path.Combine(@"D:\Games\MyGame", "bin", "MyGame.exe"), game.Exe);
        Assert.Null(game.LaunchUri);
    }

    [Theory]
    [InlineData("", "Game", @"D:\Games", null)]
    [InlineData("123", "Game", "", null)]
    [InlineData("123", "Game", @"relative\Games", null)]
    [InlineData("MyGame", "Game", @"D:\Games", @"..\outside.exe")]
    public void RejectsInvalidEaRegistryEntries(string key, string name, string install, string? exe)
    {
        Assert.Null(Games.ParseEaRegistryGame(key, name, install, exe));
    }
}
