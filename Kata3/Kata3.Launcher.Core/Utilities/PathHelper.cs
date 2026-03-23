using Kata3.Launcher.Core.Exceptions;

namespace Kata3.Launcher.Core.Utilities;

/// <summary>
/// 路径操作辅助类
/// </summary>
public static class PathHelper
{
    /// <summary>
    /// 获取原生库目录路径
    /// </summary>
    /// <param name="minecraftRoot">Minecraft 根目录</param>
    /// <param name="versionId">版本ID</param>
    /// <param name="isolated">是否使用隔离目录</param>
    /// <returns>原生库目录路径</returns>
    /// <exception cref="ArgumentException">当输入参数无效时抛出</exception>
    public static string GetNativeDirectory(string minecraftRoot, string versionId, bool isolated)
    {
        if (string.IsNullOrWhiteSpace(minecraftRoot))
            throw new ArgumentException("Minecraft 根目录不能为空", nameof(minecraftRoot));
        
        if (string.IsNullOrWhiteSpace(versionId))
            throw new ArgumentException("版本ID不能为空", nameof(versionId));

        return isolated
            ? Path.Combine(minecraftRoot, "versions", versionId, "natives")
            : Path.Combine(Path.GetTempPath(), "kata3_natives", versionId);
    }
}