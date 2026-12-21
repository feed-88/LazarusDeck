using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public sealed class EaDipManifestTests
{
    [Fact]
    public void ParsesTitanfall2DiPManifestAndResolvesExecutableUnderCustomInstallRoot()
    {
        const string xml = """
            <DiPManifest version="4.0">
              <gameTitles>
                <gameTitle locale="en_US">Titanfall™ 2</gameTitle>
                <gameTitle locale="it_IT">Titanfall™ 2</gameTitle>
              </gameTitles>
              <runtime>
                <launcher>
                  <name locale="it_IT">Titanfall™ 2 (Italiano)</name>
                  <filePath>[HKEY_LOCAL_MACHINE\SOFTWARE\Respawn\Titanfall2\Install Dir]Titanfall2.exe</filePath>
                  <trial>0</trial>
                </launcher>
                <launcher>
                  <filePath>[HKEY_LOCAL_MACHINE\SOFTWARE\Respawn\Titanfall2\Install Dir]Titanfall2_trial.exe</filePath>
                  <trial>1</trial>
                </launcher>
              </runtime>
            </DiPManifest>
            """;

        var game = Games.ParseEaDipManifest(xml, "Titanfall2", @"D:\EA\Titanfall2");

        Assert.NotNull(game);
        Assert.Equal("ea:Titanfall2", game.Id);
        Assert.Equal("Titanfall™ 2", game.Name);
        Assert.Equal("ea", game.Src);
        Assert.Equal(Path.Combine(@"D:\EA\Titanfall2", "Titanfall2.exe"), game.Exe);
        Assert.Equal(@"D:\EA\Titanfall2", game.WorkDir);
        Assert.Equal(@"D:\EA\Titanfall2", game.InstallPath);
        Assert.Null(game.LaunchUri);
    }

    [Fact]
    public void RejectsDiPManifestExecutableThatEscapesInstallRoot()
    {
        const string xml = """
            <DiPManifest>
              <gameTitles><gameTitle locale="it_IT">Example</gameTitle></gameTitles>
              <runtime><launcher>
                <filePath>[HKEY_LOCAL_MACHINE\SOFTWARE\Vendor\Game\Install Dir]..\outside.exe</filePath>
                <trial>0</trial>
              </launcher></runtime>
            </DiPManifest>
            """;

        Assert.Null(Games.ParseEaDipManifest(xml, "Game", @"D:\Games\Example"));
    }
}
