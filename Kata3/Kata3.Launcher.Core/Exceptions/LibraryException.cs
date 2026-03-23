namespace Kata3.Launcher.Core.Exceptions;

/// <summary>
/// 库文件相关异常
/// </summary>
public sealed class LibraryException : LauncherException
{
    private LibraryException(string errorCode, string message) : base(errorCode, message)
    {
    }

    private LibraryException(string errorCode, string message, Exception innerException) 
        : base(errorCode, message, innerException)
    {
    }

    /// <summary>
    /// 库文件不存在
    /// </summary>
    public static LibraryException NotFound(string artifactPath) => new(
        "LIBRARY_NOT_FOUND",
        $"库文件不存在：{artifactPath}"
    );

    /// <summary>
    /// 库文件下载失败
    /// </summary>
    public static LibraryException DownloadFailed(string artifact, string url, Exception innerException) => new(
        "LIBRARY_DOWNLOAD_FAILED",
        $"下载库文件失败：{artifact}\nURL: {url}",
        innerException
    );

    /// <summary>
    /// 库文件校验和验证失败
    /// </summary>
    public static LibraryException ChecksumFailed(string artifact, string expected, string actual) => new(
        "LIBRARY_CHECKSUM_FAILED",
        $"库文件校验和验证失败：{artifact}\n期望：{expected}\n实际：{actual}"
    );

    /// <summary>
    /// 原生库解压失败
    /// </summary>
    public static LibraryException ExtractFailed(string jarPath, Exception innerException) => new(
        "LIBRARY_EXTRACT_FAILED",
        $"解压原生库失败：{jarPath}",
        innerException
    );
}
