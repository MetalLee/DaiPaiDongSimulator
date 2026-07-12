using Godot;
using NightHongKong.Core.Content;
using NightHongKong.DaiPaiDong.Content;

namespace NightHongKong.DaiPaiDong.Tests.Scenes;

public partial class ContentValidationRunner : Node
{
    public override void _Ready()
    {
        var contentPath = GetContentPath();
        var loadResult = new ContentCatalogLoader().LoadDirectory(contentPath);
        var issues = loadResult.Issues.Concat(ContentValidator.Validate(loadResult.Catalog)).ToArray();

        foreach (var issue in issues)
        {
            var message = $"[CONTENT:{issue.Code}] {issue.Path}: {issue.Message}";
            if (issue.Severity == ContentIssueSeverity.Error)
            {
                GD.PushError(message);
            }
            else
            {
                GD.PushWarning(message);
            }
        }

        if (issues.Any(issue => issue.Severity == ContentIssueSeverity.Error))
        {
            GD.Print($"[CONTENT_VALIDATION] FAIL path={contentPath} issues={issues.Length}");
            GetTree().Quit(1);
            return;
        }

        GD.Print($"[CONTENT_VALIDATION] PASS path={contentPath} entries={loadResult.Catalog.Entries.Count}");
        GetTree().Quit(0);
    }

    private static string GetContentPath()
    {
        const string prefix = "--content-path=";
        var argument = OS.GetCmdlineUserArgs().FirstOrDefault(value => value.StartsWith(prefix, StringComparison.Ordinal));
        return argument is null ? "res://data" : argument[prefix.Length..];
    }
}
