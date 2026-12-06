namespace Dws.Core.Processes;

/// <summary>
/// Finds the file to start for a program name. On Windows it prefers a native
/// executable (.exe, .com) and refuses .cmd and .bat shims, because arguments
/// that contain JSON do not survive cmd.exe quoting.
/// </summary>
public sealed class ExecutableResolver
{
    private static readonly string[] NativeExtensions = [".exe", ".com"];
    private static readonly string[] ShimExtensions = [".cmd", ".bat"];

    private readonly IReadOnlyList<string> _searchDirectories;
    private readonly Func<string, bool> _fileExists;
    private readonly bool _isWindows;

    public ExecutableResolver(IReadOnlyList<string> searchDirectories, Func<string, bool> fileExists, bool isWindows)
    {
        _searchDirectories = searchDirectories;
        _fileExists = fileExists;
        _isWindows = isWindows;
    }

    /// <summary>
    /// A resolver for the current machine, searching the directories of PATH.
    /// </summary>
    public static ExecutableResolver ForCurrentMachine()
    {
        var path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        var directories = path
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(d => d.Trim().Trim('"'))
            .Where(d => d.Length > 0)
            .ToArray();
        return new ExecutableResolver(directories, File.Exists, OperatingSystem.IsWindows());
    }

    /// <summary>
    /// Returns the path to start. Throws <see cref="ProcessLaunchException"/> when the
    /// program is not found, or on Windows when only a shim exists.
    /// </summary>
    public string Resolve(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("File name is empty.", nameof(fileName));
        }

        var directory = Path.GetDirectoryName(fileName);
        var directories = string.IsNullOrEmpty(directory) ? _searchDirectories : [directory];
        var name = Path.GetFileName(fileName);

        return _isWindows ? ResolveWindows(fileName, name, directories) : ResolveUnix(fileName, name, directories);
    }

    private string ResolveUnix(string fileName, string name, IReadOnlyList<string> directories) =>
        FindFirst([name], directories) ?? throw NotFound(fileName);

    private string ResolveWindows(string fileName, string name, IReadOnlyList<string> directories)
    {
        if (HasExtension(name, ShimExtensions))
        {
            throw ShimOnly(name, FindFirst([name], directories) ?? fileName);
        }

        // Native executables are searched in every directory before any shim is considered,
        // so a native claude.exe later on PATH wins over an earlier claude.cmd.
        var nativeNames = HasExtension(name, NativeExtensions) ? [name] : NativeExtensions.Select(e => name + e);
        var native = FindFirst(nativeNames, directories);
        if (native is not null)
        {
            return native;
        }

        var shim = FindFirst(ShimExtensions.Select(e => name + e), directories);
        throw shim is null ? NotFound(fileName) : ShimOnly(name, shim);
    }

    private string? FindFirst(IEnumerable<string> names, IReadOnlyList<string> directories) =>
        names.SelectMany(n => directories.Select(d => Path.Combine(d, n))).FirstOrDefault(_fileExists);

    private static bool HasExtension(string name, string[] extensions) =>
        extensions.Any(e => name.EndsWith(e, StringComparison.OrdinalIgnoreCase));

    private static ProcessLaunchException NotFound(string fileName) =>
        new($"Program '{fileName}' was not found. Install it and make sure it is on PATH.");

    private static ProcessLaunchException ShimOnly(string name, string shimPath) =>
        new($"Program '{name}' resolves only to the shim '{shimPath}'. " +
            "dws does not run .cmd or .bat shims because cmd.exe breaks quoted arguments. " +
            "Install a native .exe and put it on PATH.");
}
