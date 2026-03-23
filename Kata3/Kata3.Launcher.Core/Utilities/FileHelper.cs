using Kata3.Launcher.Core.Exceptions;

namespace Kata3.Launcher.Core.Utilities;

/// <summary>
/// 文件操作辅助类
/// </summary>
public static class FileHelper
{
    /// <summary>
    /// 确保目录存在，如果不存在则创建
    /// </summary>
    /// <param name="path">目录路径</param>
    /// <exception cref="ArgumentException">当路径无效时抛出</exception>
    public static void EnsureDirectoryExists(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("目录路径不能为空", nameof(path));
        
        try
        {
            Directory.CreateDirectory(path);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"无法创建目录：{path}", ex);
        }
    }
}