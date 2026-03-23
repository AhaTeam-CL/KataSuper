using System.Runtime.InteropServices;
using Kata3.Launcher.Core.Exceptions;

namespace Kata3.Launcher.Core.Utilities;

/// <summary>
/// 操作系统帮助类
/// </summary>
public class OsHelper
{
    /// <summary>
    /// 当前操作系统
    /// </summary>
    public PlatformID CurrentOs { get; }

    public OsHelper()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            CurrentOs = PlatformID.Win32NT;
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            CurrentOs = PlatformID.Unix;
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            CurrentOs = PlatformID.MacOSX;
        else
            CurrentOs = PlatformID.Other;
    }

    /// <summary>
    /// 判断是否匹配指定的操作系统条件
    /// </summary>
    /// <param name="osName">操作系统名称</param>
    /// <param name="osVersion">操作系统版本</param>
    /// <param name="osArch">操作系统架构</param>
    /// <returns>是否匹配</returns>
    public bool Matches(string? osName, string? osVersion = null, string? osArch = null)
    {
        if (string.IsNullOrEmpty(osName))
            return true;

        bool nameMatch = osName.ToLowerInvariant() switch
        {
            "windows" => CurrentOs == PlatformID.Win32NT,
            "linux" => CurrentOs == PlatformID.Unix,
            "osx" => CurrentOs == PlatformID.MacOSX,
            _ => false
        };

        if (!nameMatch) return false;

        // 版本和架构检查可扩展（目前忽略）
        return true;
    }
}