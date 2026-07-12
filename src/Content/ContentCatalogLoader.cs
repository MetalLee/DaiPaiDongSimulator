using Godot;
using NightHongKong.Core.Content;
using NightHongKong.DaiPaiDong.Content.Definitions;

namespace NightHongKong.DaiPaiDong.Content;

public sealed class ContentCatalogLoader
{
    public ContentLoadResult LoadDirectory(string resourceDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceDirectory);

        var paths = new List<string>();
        var issues = new List<ContentIssue>();
        CollectResourcePaths(NormalizeDirectory(resourceDirectory), paths, issues);
        paths.Sort(StringComparer.Ordinal);

        var definitions = new List<LoadedContentDefinition>();
        foreach (var path in paths)
        {
            var resource = ResourceLoader.Load(path);
            if (resource is null)
            {
                issues.Add(new ContentIssue(ContentIssueCodes.LoadFailed, path, "Godot could not load this resource."));
            }
            else if (resource is not ContentDefinition definition)
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.UnsupportedResource,
                    path,
                    $"Resource type '{resource.GetType().Name}' is not a ContentDefinition."));
            }
            else
            {
                definitions.Add(new LoadedContentDefinition(path, definition));
            }
        }

        return new ContentLoadResult(new ContentCatalog(definitions), issues.AsReadOnly());
    }

    private static void CollectResourcePaths(
        string directoryPath,
        ICollection<string> paths,
        ICollection<ContentIssue> issues)
    {
        using var directory = DirAccess.Open(directoryPath);
        if (directory is null)
        {
            issues.Add(new ContentIssue(
                ContentIssueCodes.LoadFailed,
                directoryPath,
                $"Could not open content directory: {DirAccess.GetOpenError()}."));
            return;
        }

        directory.ListDirBegin();
        while (true)
        {
            var name = directory.GetNext();
            if (string.IsNullOrEmpty(name))
            {
                break;
            }

            if (name.StartsWith(".", StringComparison.Ordinal))
            {
                continue;
            }

            var path = $"{directoryPath}/{name}";
            if (directory.CurrentIsDir())
            {
                CollectResourcePaths(path, paths, issues);
            }
            else if (name.EndsWith(".tres", StringComparison.Ordinal))
            {
                paths.Add(path);
            }
        }

        directory.ListDirEnd();
    }

    private static string NormalizeDirectory(string path) => path.TrimEnd('/');
}
