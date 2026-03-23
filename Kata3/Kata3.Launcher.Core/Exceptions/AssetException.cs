namespace Kata3.Launcher.Core.Exceptions;

/// <summary>
/// 资源文件相关异常
/// </summary>
public sealed class AssetException : LauncherException
{
    private AssetException(string errorCode, string message) : base(errorCode, message)
    {
    }

    private AssetException(string errorCode, string message, Exception innerException) 
        : base(errorCode, message, innerException)
    {
    }

    /// <summary>
    /// 资源索引下载失败
    /// </summary>
    public static AssetException IndexDownloadFailed(string url, Exception innerException) => new(
        "ASSET_INDEX_DOWNLOAD_FAILED",
        $"下载资源索引失败：{url}",
        innerException
    );

    /// <summary>
    /// 资源索引解析失败
    /// </summary>
    public static AssetException IndexParseFailed(string path, Exception innerException) => new(
        "ASSET_INDEX_PARSE_FAILED",
        $"解析资源索引失败：{path}",
        innerException
    );

    /// <summary>
    /// 资源文件下载失败
    /// </summary>
    public static AssetException DownloadFailed(string assetName, string url, Exception innerException) => new(
        "ASSET_DOWNLOAD_FAILED",
        $"下载资源文件失败：{assetName} ({url})",
        innerException
    );

    /// <summary>
    /// 资源文件校验和不匹配
    /// </summary>
    public static AssetException ChecksumMismatch(string assetName, string expected, string actual) => new(
        "ASSET_CHECKSUM_MISMATCH",
        $"资源文件校验和不匹配：{assetName}\n期望：{expected}\n实际：{actual}"
    );
}
