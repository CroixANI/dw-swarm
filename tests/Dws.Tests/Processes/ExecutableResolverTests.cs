using Dws.Core.Processes;

namespace Dws.Tests.Processes;

public class ExecutableResolverTests
{
    private static readonly string BinDir = Path.GetFullPath(Path.Combine("fake-root", "bin"));
    private static readonly string NpmDir = Path.GetFullPath(Path.Combine("fake-root", "npm"));

    private static ExecutableResolver Windows(params string[] existing) =>
        new([NpmDir, BinDir], new HashSet<string>(existing).Contains, isWindows: true);

    private static ExecutableResolver Unix(params string[] existing) =>
        new([NpmDir, BinDir], new HashSet<string>(existing).Contains, isWindows: false);

    [Fact]
    public void Windows_FindsExe()
    {
        var exe = Path.Combine(BinDir, "git.exe");

        Assert.Equal(exe, Windows(exe).Resolve("git"));
    }

    [Fact]
    public void Windows_PrefersExeOnLaterDirectoryOverEarlierShim()
    {
        var shim = Path.Combine(NpmDir, "claude.cmd");
        var exe = Path.Combine(BinDir, "claude.exe");

        Assert.Equal(exe, Windows(shim, exe).Resolve("claude"));
    }

    [Theory]
    [InlineData("claude.cmd")]
    [InlineData("claude.bat")]
    public void Windows_FailsWhenOnlyShimExists(string shimName)
    {
        var shim = Path.Combine(NpmDir, shimName);

        var ex = Assert.Throws<ProcessLaunchException>(() => Windows(shim).Resolve("claude"));

        Assert.Contains(shim, ex.Message);
        Assert.Contains("shim", ex.Message);
    }

    [Fact]
    public void Windows_RefusesExplicitShimName()
    {
        var shim = Path.Combine(NpmDir, "claude.cmd");

        var ex = Assert.Throws<ProcessLaunchException>(() => Windows(shim).Resolve("claude.cmd"));

        Assert.Contains("shim", ex.Message);
    }

    [Fact]
    public void Windows_FailsWhenNothingExists()
    {
        var ex = Assert.Throws<ProcessLaunchException>(() => Windows().Resolve("claude"));

        Assert.Contains("'claude' was not found", ex.Message);
    }

    [Fact]
    public void Unix_FindsFileInFirstDirectoryThatHasIt()
    {
        var first = Path.Combine(NpmDir, "git");
        var second = Path.Combine(BinDir, "git");

        Assert.Equal(first, Unix(first, second).Resolve("git"));
    }

    [Fact]
    public void Unix_FailsWhenNothingExists()
    {
        var ex = Assert.Throws<ProcessLaunchException>(() => Unix().Resolve("git"));

        Assert.Contains("'git' was not found", ex.Message);
    }

    [Fact]
    public void PathWithDirectoryIsNotSearchedOnPath()
    {
        var onPath = Path.Combine(BinDir, "tool");
        var explicitPath = Path.Combine(Path.GetFullPath("elsewhere"), "tool");

        Assert.Equal(explicitPath, Unix(onPath, explicitPath).Resolve(explicitPath));
        Assert.Throws<ProcessLaunchException>(() => Unix(onPath).Resolve(explicitPath));
    }

    [Fact]
    public void EmptyNameThrows()
    {
        Assert.Throws<ArgumentException>(() => Unix().Resolve(" "));
    }
}
