using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public sealed class GamesResilienceTests
{
    const string ValidEpicManifest = """
        {
          "AppName": "StressGame",
          "DisplayName": "Stress Game",
          "InstallLocation": "D:\\Stress\\Epic\\StressGame",
          "LaunchExecutable": "Binaries\\Win64\\StressGame.exe",
          "CatalogNamespace": "stress",
          "CatalogItemId": "123456",
          "AppName": "StressGame"
        }
        """;

    const string ValidEaDipManifest = """
        <DiPManifest>
          <gameTitles><gameTitle locale="it_IT">Stress EA Game</gameTitle></gameTitles>
          <runtime><launcher>
            <filePath>[HKEY_LOCAL_MACHINE\\SOFTWARE\\Stress\\Game\\Install Dir]Stress.exe</filePath>
            <trial>0</trial>
          </launcher></runtime>
        </DiPManifest>
        """;

    [Theory]
    [InlineData("")]
    [InlineData("{")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("\"text\"")]
    [InlineData("{\"AppName\":true,\"DisplayName\":[],\"InstallLocation\":{}}")]
    public void EpicParser_ReturnsNullForMalformedOrUnexpectedJson(string json)
    {
        var exception = Record.Exception(() => Games.ParseEpicManifest(json));

        Assert.Null(exception);
        Assert.Null(Games.ParseEpicManifest(json));
    }

    [Fact]
    public void EpicParser_DoesNotCrashOnLargeTruncatedManifest()
    {
        string payload = "{\"AppName\":\"" + new string('X', 256 * 1024);

        var exception = Record.Exception(() => Games.ParseEpicManifest(payload));

        Assert.Null(exception);
        Assert.Null(Games.ParseEpicManifest(payload));
    }

    [Fact]
    public void SteamParser_ReturnsEmptyForNullEmptyAndMalformedInput()
    {
        Assert.Empty(Games.ParseSteamLibraryPaths(null!));
        Assert.Empty(Games.ParseSteamLibraryPaths(""));
        Assert.Empty(Games.ParseSteamLibraryPaths("\"libraryfolders\" { \"broken\" "));
        Assert.Empty(Games.ParseSteamLibraryPaths(new string('\\', 4096)));
    }

    [Fact]
    public void EaDipParser_ContainsMalformedXmlAndExternalEntityPayloads()
    {
        const string malformed = "<DiPManifest><runtime><launcher>";
        const string externalEntity = """
            <!DOCTYPE root [<!ENTITY xxe SYSTEM "file:///C:/Windows/win.ini">]>
            <DiPManifest><gameTitles><gameTitle>&xxe;</gameTitle></gameTitles></DiPManifest>
            """;

        Assert.Null(Games.ParseEaDipManifest(malformed, "BadXml", @"D:\Stress\EA"));
        Assert.Null(Games.ParseEaDipManifest(externalEntity, "Xxe", @"D:\Stress\EA"));
    }

    [Fact]
    public void LauncherParsers_SurviveRepeatedParallelStress()
    {
        const string vdf = """
            "libraryfolders"
            {
              "0" { "path" "C:\\Steam" }
              "1" { "path" "D:\\SteamLibrary" }
              "2" { "path" "D:\\SteamLibrary" }
            }
            """;

        Parallel.For(0, 8, _ =>
        {
            for (int i = 0; i < 250; i++)
            {
                var epic = Games.ParseEpicManifest(ValidEpicManifest);
                Assert.NotNull(epic);
                Assert.Equal(@"D:\Stress\Epic\StressGame", epic.InstallPath);
                Assert.Equal(@"D:\Stress\Epic\StressGame", epic.WorkDir);

                var libraries = Games.ParseSteamLibraryPaths(vdf);
                Assert.Contains(@"C:\Steam", libraries);
                Assert.Contains(@"D:\SteamLibrary", libraries);
                Assert.Equal(2, libraries.Count);

                var ea = Games.ParseEaRegistryGame(
                    "123456", "Stress EA Game", @"E:\Stress\EA", null);
                Assert.NotNull(ea);
                Assert.Equal(@"E:\Stress\EA", ea.InstallPath);

                var dip = Games.ParseEaDipManifest(
                    ValidEaDipManifest, "StressDip", @"F:\Stress\EA");
                Assert.NotNull(dip);
                Assert.Equal(@"F:\Stress\EA", dip.InstallPath);

                Assert.Null(Games.ParseEpicManifest("{invalid-json"));
                Assert.Null(Games.ParseEaDipManifest("<broken", "Broken", @"D:\Stress\EA"));
            }
        });
    }
}
