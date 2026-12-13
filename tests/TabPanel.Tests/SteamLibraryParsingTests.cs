using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public sealed class SteamLibraryParsingTests
{
    [Fact]
    public void ParsesLibraryFoldersAndUnescapesWindowsPaths()
    {
        const string vdf = """
            "libraryfolders"
            {
                "0" { "path" "C:\\Program Files (x86)\\Steam" }
                "1" { "path" "D:\\SteamLibrary" }
            }
            """;

        var paths = Games.ParseSteamLibraryPaths(vdf);

        Assert.Contains(@"C:\Program Files (x86)\Steam", paths);
        Assert.Contains(@"D:\SteamLibrary", paths);
    }

    [Fact]
    public void IgnoresEmptyAndDuplicatePaths()
    {
        const string vdf = """
            "libraryfolders"
            {
                "0" { "path" "D:\\Games" }
                "1" { "path" "D:\\Games" }
                "2" { "path" "d:\\games" }
                "3" { "path" "" }
            }
            """;

        var paths = Games.ParseSteamLibraryPaths(vdf);

        Assert.Single(paths);
        Assert.Equal(@"D:\Games", paths[0]);
    }

    [Fact]
    public void ReturnsEmptyForMalformedOrMissingLibraryData()
    {
        Assert.Empty(Games.ParseSteamLibraryPaths(""));
        Assert.Empty(Games.ParseSteamLibraryPaths("\"libraryfolders\" { \"1\" { \"apps\" {} } }"));
    }
}
