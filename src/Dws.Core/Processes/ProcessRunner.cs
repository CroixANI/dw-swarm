using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace Dws.Core.Processes;

/// <summary>
/// Starts real processes. Arguments go through <see cref="ProcessStartInfo.ArgumentList"/>,
/// standard input is written while standard output and standard error are read, so
/// large input or output cannot deadlock.
/// </summary>
public sealed class ProcessRunner : IProcessRunner
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    private readonly ExecutableResolver _resolver;

    public ProcessRunner()
        : this(ExecutableResolver.ForCurrentMachine())
    {
    }

    public ProcessRunner(ExecutableResolver resolver)
    {
        _resolver = resolver;
    }

    public async Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var startInfo = new ProcessStartInfo(_resolver.Resolve(request.FileName))
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardInputEncoding = Utf8,
            StandardOutputEncoding = Utf8,
            StandardErrorEncoding = Utf8,
        };
        foreach (var argument in request.Arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        if (request.WorkingDirectory is not null)
        {
            startInfo.WorkingDirectory = request.WorkingDirectory;
        }

        using var process = new Process { StartInfo = startInfo };
        try
        {
            process.Start();
        }
        catch (Win32Exception ex)
        {
            throw new ProcessLaunchException($"Could not start '{request.FileName}': {ex.Message}", ex);
        }

        var killed = false;
        using var registration = cancellationToken.Register(() =>
        {
            // Set the flag before the kill so the exit cannot be seen without it.
            killed = true;
            TryKill(process);
        });

        var stdinTask = WriteStdinAsync(process, request.Stdin);
        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync(CancellationToken.None);
        await Task.WhenAll(stdinTask, stdoutTask, stderrTask);

        if (killed)
        {
            throw new OperationCanceledException(cancellationToken);
        }

        return new ProcessResult(process.ExitCode, await stdoutTask, await stderrTask);
    }

    private static async Task WriteStdinAsync(Process process, string? text)
    {
        try
        {
            if (text is not null)
            {
                await process.StandardInput.WriteAsync(text);
            }

            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // The process exited without reading all of its input. Its exit code tells the story.
        }
    }

    private static void TryKill(Process process)
    {
        try
        {
            process.Kill(entireProcessTree: true);
        }
        catch (InvalidOperationException)
        {
            // Already exited.
        }
        catch (Win32Exception)
        {
            // Could not kill; the wait below still ends when the process does.
        }
        catch (AggregateException)
        {
            // Some child in the tree could not be killed. Must not escape into the token source.
        }
    }
}
