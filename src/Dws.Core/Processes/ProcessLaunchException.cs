namespace Dws.Core.Processes;

/// <summary>
/// The program could not be found or started. The message is meant to be shown to the user.
/// </summary>
public sealed class ProcessLaunchException : Exception
{
    public ProcessLaunchException(string message)
        : base(message)
    {
    }

    public ProcessLaunchException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
