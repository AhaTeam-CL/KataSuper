using System.Net.Http;
using System.Security.Cryptography;
using Kata3.Launcher.Core.Exceptions;

namespace Kata3.Launcher.Core.Utilities;

/// <summary>
/// HTTP 文件下载器
/// </summary>
public class HttpDownloader : IDisposable
{
    private readonly HttpClient _httpClient;
    private bool _disposed;

    public HttpDownloader()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10) // 设置合理的超时时间
        };
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Kata3-Launcher/1.0");
    }

    /// <summary>
    /// 下载文件并验证 SHA1 校验和
    /// </summary>
    public async Task DownloadFileAsync(string url, string destinationPath, string? expectedSha1 = null, CancellationToken token = default)
    {
        // 参数验证
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL 不能为空", nameof(url));
        
        if (string.IsNullOrWhiteSpace(destinationPath))
            throw new ArgumentException("目标路径不能为空", nameof(destinationPath));

        string tempPath = destinationPath + ".tmp";
        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);

        try
        {
            await CleanupTempFileAsync(tempPath, token);
            await DownloadToTempFileAsync(url, tempPath, token);
            await VerifyChecksumAsync(tempPath, expectedSha1, url);
            await MoveFileSafelyAsync(tempPath, destinationPath);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // 取消操作，不抛出异常
            CleanupTempFileQuietly(tempPath);
            throw;
        }
        catch (HttpRequestException ex)
        {
            CleanupTempFileQuietly(tempPath);
            throw DownloadException.HttpRequestFailed(url, (int?)ex.StatusCode ?? 0, ex);
        }
        catch (Exception ex) when (ex is not LauncherException)
        {
            CleanupTempFileQuietly(tempPath);
            throw DownloadException.FileDownloadFailed(url, destinationPath, ex);
        }
    }

    /// <summary>
    /// 清理临时文件
    /// </summary>
    private async Task CleanupTempFileAsync(string tempPath, CancellationToken token)
    {
        if (!File.Exists(tempPath))
            return;

        try
        {
            File.Delete(tempPath);
        }
        catch
        {
            // 如果删除失败，等待后重试
            await Task.Delay(100, token);
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    /// <summary>
    /// 静默清理临时文件（忽略错误）
    /// </summary>
    private static void CleanupTempFileQuietly(string tempPath)
    {
        try
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
        catch
        {
            // 忽略清理错误
        }
    }

    /// <summary>
    /// 下载到临时文件
    /// </summary>
    private async Task DownloadToTempFileAsync(string url, string tempPath, CancellationToken token)
    {
        using var response = await _httpClient.GetAsync(
            url, 
            HttpCompletionOption.ResponseHeadersRead, 
            token
        );
        
        response.EnsureSuccessStatusCode();

        await using var contentStream = await response.Content.ReadAsStreamAsync(token);
        await using var fileStream = new FileStream(
            tempPath, 
            FileMode.Create, 
            FileAccess.Write, 
            FileShare.None, 
            bufferSize: 8192, 
            useAsync: true
        );
        
        await contentStream.CopyToAsync(fileStream, token);
    }

    /// <summary>
    /// 验证文件 SHA1 校验和
    /// </summary>
    private static async Task VerifyChecksumAsync(string filePath, string? expectedSha1, string url)
    {
        if (string.IsNullOrEmpty(expectedSha1))
            return;

        string actualSha1 = await ComputeSha1Async(filePath);
        
        if (!actualSha1.Equals(expectedSha1, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(filePath);
            throw DownloadException.ChecksumVerificationFailed(filePath, expectedSha1, actualSha1);
        }
    }

    /// <summary>
    /// 安全地移动文件
    /// </summary>
    private static async Task MoveFileSafelyAsync(string sourcePath, string destinationPath)
    {
        if (File.Exists(destinationPath))
        {
            File.Delete(destinationPath);
        }
        
        await Task.Run(() => File.Move(sourcePath, destinationPath));
    }

    /// <summary>
    /// 计算文件的 SHA1 哈希值
    /// </summary>
    private static async Task<string> ComputeSha1Async(string filePath)
    {
        using var sha1 = SHA1.Create();
        await using var stream = File.OpenRead(filePath);
        byte[] hash = await sha1.ComputeHashAsync(stream);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _httpClient?.Dispose();
            }
            _disposed = true;
        }
    }
}