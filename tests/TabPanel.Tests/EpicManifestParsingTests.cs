using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public sealed class EpicManifestParsingTests
{
    [Fact]
    public void ParsesEglv2ManifestAndBuildsLaunchUri()
    {
        const string json = """
            {
              "bIsIncompleteInstall": false,
              "LaunchExecutable": "en_us/client/bin/pc/wwzRetailEgs.exe",
              "DisplayName": "World War Z",
              "InstallLocation": "D:\\Epic Games\\WorldWarZ",
              "CatalogNamespace": "wombat",
              "CatalogItemId": "ec6ed5344a904ea78729113d80818d18",
              "AppName": "Wombat"
            }
            """;

        var game = Games.ParseEpicManifest(json);

        Assert.NotNull(game);
        Assert.Equal("epic:Wombat", game.Id);
        Assert.Equal("World War Z", game.Name);
        Assert.Equal("epic", game.Src);
        Assert.Equal(@"D:\Epic Games\WorldWarZ", game.InstallPath);
        Assert.Equal(Path.Combine(@"D:\Epic Games\WorldWarZ", "en_us", "client", "bin", "pc", "wwzRetailEgs.exe"), game.Exe);
        Assert.Contains("wombat%3Aec6ed5344a904ea78729113d80818d18%3AWombat", game.LaunchUri);
    }

    [Fact]
    public void IgnoresIncompleteInstallationsAndAddons()
    {
        const string incomplete = """
            {"AppName":"Game","DisplayName":"Game","InstallLocation":"D:\\Game","bIsIncompleteInstall":true}
            """;
        const string addon = """
            {"AppName":"DLC","MainGameAppName":"Game","DisplayName":"DLC","InstallLocation":"D:\\Game"}
            """;

        Assert.Null(Games.ParseEpicManifest(incomplete));
        Assert.Null(Games.ParseEpicManifest(addon));
    }

    [Fact]
    public void DoesNotAcceptExecutableOutsideInstallFolder()
    {
        const string json = """
            {
              "AppName":"Game",
              "DisplayName":"Game",
              "InstallLocation":"D:\\Game",
              "LaunchExecutable":"..\\outside.exe"
            }
            """;

        Assert.Null(Games.ParseEpicManifest(json));
    }
}
