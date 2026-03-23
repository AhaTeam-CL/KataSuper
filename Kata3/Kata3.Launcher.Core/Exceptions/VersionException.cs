namespace Kata3.Launcher.Core.Exceptions;

/// <summary>
/// 版本文件相关异常
/// </summary>
public sealed class VersionException : LauncherException
{
    public string? VersionId { get; }

    private VersionException(string errorCode, string message) : base(errorCode, message)
    {
    }

    private VersionException(string errorCode, string message, Exception innerException) 
        : base(errorCode, message, innerException)
    {
    }

    /// <summary>
    /// 版本目录不存在
    /// </summary>
    public static VersionException DirectoryNotFound(string versionId, string path) => new(
        "VERSION_DIR_NOT_FOUND",
        $"版本 '{versionId}' 的目录不存在：{path}"
    );

    /// <summary>
    /// 版本配置文件不存在
    /// </summary>
    public static VersionException JsonNotFound(string versionId) => new(
        "VERSION_JSON_NOT_FOUND",
        $"版本 '{versionId}' 的配置文件 (version.json) 不存在"
    );

    /// <summary>
    /// 版本配置文件解析失败
    /// </summary>
    public static VersionException ParseFailed(string path, Exception innerException) => new(
        "VERSION_PARSE_FAILED",
        $"解析版本配置文件失败：{path}",
        innerException
    );

    /// <summary>
    /// 版本信息不完整
    /// </summary>
    public static VersionException Incomplete(string versionId, string missingField) => new(
        "VERSION_INCOMPLETE",
        $"版本 '{versionId}' 的信息不完整，缺少：{missingField}"
    );
}
