namespace Dws.Core.Processes;

/// <summary>
/// The only way Dws.Core starts external programs (git, gh, claude).
/// </summary>
public interface IProcessRunner
{
    /// <summary>
    /// Runs the program to completion. A non-zero exit code is returned in the
    /// result, not thrown. Throws <see cref="ProcessLaunchException"/> when the
    /// program cannot be found or started, and <see cref="OperationCanceledException"/>
    /// after killing the process when the token is cancelled.
    /// </summary>
    Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken = default);
}
