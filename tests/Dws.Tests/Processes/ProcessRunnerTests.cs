using Dws.Core.Processes;

namespace Dws.Tests.Processes;

// These tests start real processes. They use git, powershell and sh, which exist on the CI runners.
public class ProcessRunnerTests
{
    private readonly ProcessRunner _runner = new();

    private static ProcessRequest Script(string unix, string windows, string? stdin = null) =>
        OperatingSystem.IsWindows()
            ? new ProcessRequest("powershell", ["-NoProfile", "-NonInteractive", "-Command", windows], Stdin: stdin)
            : new ProcessRequest("sh", ["-c", unix], Stdin: stdin);

    [Fact]
    public async Task CapturesStdoutAndExitCode()
    {
        var result = await _runner.RunAsync(new ProcessRequest("git", ["--version"]));

        Assert.Equal(0, result.ExitCode);
        Assert.StartsWith("git version", result.StdOut);
        Assert.Equal(string.Empty, result.StdErr);
    }

    [Fact]
    public async Task ReturnsNonZeroExitCodeAndStderrWithoutThrowing()
    {
        var result = await _runner.RunAsync(new ProcessRequest("git", ["definitely-not-a-command"]));

        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("definitely-not-a-command", result.StdErr);
    }

    [Fact]
    public async Task PassesArgumentsWithoutShellInterpretation()
    {
        const string tricky = "{\"a\": \"b c\"} $HOME & | > \"quoted\"";

        // git prints a value given with -c back unchanged, so it shows what arrived as an argument.
        var result = await _runner.RunAsync(new ProcessRequest("git", ["-c", "dws.test=" + tricky, "config", "--get", "dws.test"]));

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(tricky, result.StdOut.TrimEnd('\r', '\n'));
    }

    [Fact]
    public async Task SendsStdinInFull()
    {
        var text = "first\n" + new string('x', 50_000) + "\n\u00e9\u4e2d\n";

        var result = await _runner.RunAsync(
            Script("cat", "$o = [Console]::OpenStandardOutput(); [Console]::OpenStandardInput().CopyTo($o); $o.Flush()", text));

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(text, result.StdOut.Replace("\r\n", "\n"));
    }

    [Fact]
    public async Task ReadsLargeStdoutAndStderrConcurrently()
    {
        var result = await _runner.RunAsync(Script(
            "head -c 300000 /dev/zero | tr '\\0' x; head -c 300000 /dev/zero | tr '\\0' y >&2",
            "[Console]::Out.Write('x' * 300000); [Console]::Error.Write('y' * 300000)"))
            .WaitAsync(TimeSpan.FromSeconds(60));

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(300_000, result.StdOut.Length);
        Assert.Equal(300_000, result.StdErr.Length);
    }

    [Fact]
    public async Task ChildThatIgnoresLargeStdinDoesNotHang()
    {
        var result = await _runner.RunAsync(Script("exit 3", "exit 3", new string('x', 5_000_000)))
            .WaitAsync(TimeSpan.FromSeconds(60));

        Assert.Equal(3, result.ExitCode);
    }

    [Fact]
    public async Task UsesWorkingDirectory()
    {
        var dir = Directory.CreateTempSubdirectory("dws-runner-");
        try
        {
            var result = await _runner.RunAsync(
                new ProcessRequest("git", ["rev-parse", "--show-toplevel"], WorkingDirectory: dir.FullName));

            // Not a repository: git fails there, which proves it ran in that directory.
            Assert.NotEqual(0, result.ExitCode);
            Assert.Contains("not a git repository", result.StdErr);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task CancellationKillsTheProcess()
    {
        using var cts = new CancellationTokenSource();
        var run = _runner.RunAsync(Script("sleep 60", "Start-Sleep -Seconds 60"), cts.Token);

        await Task.Delay(500);
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run.WaitAsync(TimeSpan.FromSeconds(30)));
    }

    [Fact]
    public async Task MissingProgramFailsWithClearMessage()
    {
        var ex = await Assert.ThrowsAsync<ProcessLaunchException>(
            () => _runner.RunAsync(new ProcessRequest("dws-no-such-program", [])));

        Assert.Contains("dws-no-such-program", ex.Message);
    }

    [Fact]
    public async Task MissingWorkingDirectoryFailsWithClearMessage()
    {
        var missing = Path.Combine(Path.GetTempPath(), "dws-missing-" + Guid.NewGuid().ToString("N"));

        var ex = await Assert.ThrowsAsync<ProcessLaunchException>(
            () => _runner.RunAsync(new ProcessRequest("git", ["--version"], WorkingDirectory: missing)));

        Assert.Contains("git", ex.Message);
    }
}
