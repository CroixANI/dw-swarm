using Dws.Core.Processes;

namespace Dws.Tests.Processes;

/// <summary>
/// Returns recorded output instead of starting a program. The first matching
/// response wins. A request with no matching response fails the test.
/// </summary>
public sealed class FakeProcessRunner : IProcessRunner
{
    private readonly List<(Func<ProcessRequest, bool> Match, ProcessResult Result)> _responses = [];
    private readonly List<ProcessRequest> _requests = [];

    public IReadOnlyList<ProcessRequest> Requests => _requests;

    public FakeProcessRunner Respond(Func<ProcessRequest, bool> match, ProcessResult result)
    {
        _responses.Add((match, result));
        return this;
    }

    public FakeProcessRunner Respond(string fileName, string stdout, int exitCode = 0, string stderr = "") =>
        Respond(r => r.FileName == fileName, new ProcessResult(exitCode, stdout, stderr));

    public FakeProcessRunner Respond(string fileName, string firstArgument, string stdout, int exitCode = 0, string stderr = "") =>
        Respond(
            r => r.FileName == fileName && r.Arguments.Count > 0 && r.Arguments[0] == firstArgument,
            new ProcessResult(exitCode, stdout, stderr));

    public Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _requests.Add(request);
        foreach (var (match, result) in _responses)
        {
            if (match(request))
            {
                return Task.FromResult(result);
            }
        }

        throw new InvalidOperationException(
            $"No recorded response for: {request.FileName} {string.Join(' ', request.Arguments)}");
    }
}
