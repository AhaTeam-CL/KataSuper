using Kata3.Launcher.Core.Exceptions;

namespace Kata3.Launcher.Core.Error;

/// <summary>
/// 版本目录缺失异常（已废弃，请使用 VersionException）
/// </summary>
[Obsolete("Use VersionException.DirectoryNotFound instead")]
public class VersionDirectoryMissing : LauncherException
{
    public string? VersionId { get; }
    public string? ExpectedPath { get; }

    public VersionDirectoryMissing(string versionId, string expectedPath)
        : base("VERSION_DIR_MISSING", $"版本 '{versionId}' 的目录缺失：{expectedPath}")
    {
        VersionId = versionId;
        ExpectedPath = expectedPath;
    }
}