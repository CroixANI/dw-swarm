namespace Dws.Core.Processes;

/// <summary>
/// Exit code and the full text of standard output and standard error.
/// </summary>
public sealed record ProcessResult(int ExitCode, string StdOut, string StdErr);
