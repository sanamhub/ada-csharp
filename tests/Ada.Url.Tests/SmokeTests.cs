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
        // Has to stay in step with native/ADA_TAG, which is what the workflows and
        // AdaUrlUpstreamTag in Directory.Build.props both read.
        Assert.Equal("4.1.1", AdaLibrary.PinnedVersion);
    }
}
