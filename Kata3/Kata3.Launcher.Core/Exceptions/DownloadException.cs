namespace Kata3.Launcher.Core.Exceptions;

/// <summary>
/// 网络下载相关异常
/// </summary>
public sealed class DownloadException : LauncherException
{
    private DownloadException(string errorCode, string message) : base(errorCode, message)
    {
    }

    private DownloadException(string errorCode, string message, Exception innerException) 
        : base(errorCode, message, innerException)
    {
    }

    /// <summary>
    /// HTTP 请求失败
    /// </summary>
    public static DownloadException HttpRequestFailed(string url, int statusCode, Exception innerException) => new(
        "DOWNLOAD_HTTP_ERROR",
        $"HTTP 请求失败：{url}\n状态码：{statusCode}",
        innerException
    );

    /// <summary>
    /// 文件下载失败
    /// </summary>
    public static DownloadException FileDownloadFailed(string url, string destinationPath, Exception innerException) => new(
        "DOWNLOAD_FILE_FAILED",
        $"下载文件失败：{url}\n目标路径：{destinationPath}",
        innerException
    );

    /// <summary>
    /// 校验和验证失败
    /// </summary>
    public static DownloadException ChecksumVerificationFailed(string filePath, string expected, string actual) => new(
        "DOWNLOAD_CHECKSUM_FAILED",
        $"校验和验证失败：{filePath}\n期望值：{expected}\n实际值：{actual}"
    );

    /// <summary>
    /// 临时文件清理失败
    /// </summary>
    public static DownloadException TempFileCleanupFailed(string tempPath, Exception innerException) => new(
        "DOWNLOAD_TEMP_FILE_CLEANUP_FAILED",
        $"清理临时文件失败：{tempPath}",
        innerException
    );
}
