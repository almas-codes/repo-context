namespace RepoContext.Tests;

/// <summary>Copies the SampleApp fixture into a fresh temp folder, so tests can write output without touching the repo.</summary>
internal sealed class TempWorkspace : IDisposable
{
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "repo-context-tests", Guid.NewGuid().ToString("N"));

    public TempWorkspace()
    {
        CopyDirectory(Path.Combine(AppContext.BaseDirectory, "Fixtures", "SampleApp"), Root);
    }

    public void Dispose()
    {
        if (Directory.Exists(Root))
        {
            Directory.Delete(Root, recursive: true);
        }
    }

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.GetFiles(source))
        {
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
        }

        foreach (var directory in Directory.GetDirectories(source))
        {
            CopyDirectory(directory, Path.Combine(target, Path.GetFileName(directory)));
        }
    }
}
