using Dws.Core.Processes;

namespace Dws.Tests.Processes;

public class FakeProcessRunnerTests
{
    [Fact]
    public async Task ReturnsRecordedOutputAndKeepsTheRequest()
    {
        var fake = new FakeProcessRunner().Respond("gh", "issue", "{\"number\":7}");
        var request = new ProcessRequest("gh", ["issue", "view", "7"], Stdin: "in");

        var result = await fake.RunAsync(request);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("{\"number\":7}", result.StdOut);
        Assert.Same(request, Assert.Single(fake.Requests));
    }

    [Fact]
    public async Task UnmatchedRequestThrows()
    {
        var fake = new FakeProcessRunner().Respond("git", "status", "");

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => fake.RunAsync(new ProcessRequest("git", ["fetch", "origin"])));

        Assert.Contains("git fetch origin", ex.Message);
    }
}
