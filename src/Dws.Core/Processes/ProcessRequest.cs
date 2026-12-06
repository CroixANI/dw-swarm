namespace Dws.Core.Processes;

/// <summary>
/// One program run. Arguments are passed one by one and never joined into a command line.
/// </summary>
/// <param name="FileName">Program name or path. Resolved on PATH when it has no directory part.</param>
/// <param name="Arguments">Arguments, one element each.</param>
/// <param name="WorkingDirectory">Working directory, or null for the current one.</param>
/// <param name="Stdin">Text for standard input (UTF-8), or null for none. Standard input is closed after it is written.</param>
public sealed record ProcessRequest(
    string FileName,
    IReadOnlyList<string> Arguments,
    string? WorkingDirectory = null,
    string? Stdin = null);
