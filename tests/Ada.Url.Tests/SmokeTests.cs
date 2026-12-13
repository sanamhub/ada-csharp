using Ada.Url;
using Xunit;

namespace Ada.Url.Tests;

/// <summary>
/// Checks that do not need the native library loaded.
/// </summary>
public class SmokeTests
{
    [Fact]
    public void PinnedVersion_MatchesTheTagWeBuild()
    {
        // native/ADA_TAG is what every build uses. The property is written by hand, so this is
        // what stops the two disagreeing.
        string tag = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ADA_TAG")).Trim();
        Assert.Equal(tag.TrimStart('v'), AdaLibrary.PinnedVersion);
    }
}
