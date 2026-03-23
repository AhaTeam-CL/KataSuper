using Kata3.Launcher.Core.Models.Launch;
using Kata3.Launcher.Core.Models.Minecraft;
using Kata3.Launcher.Core.Services.Asset;
using Kata3.Launcher.Core.Services.Launch;
using Kata3.Launcher.Core.Services.Library;
using Kata3.Launcher.Core.Services.Version;
using Kata3.Launcher.Core.Utilities;

namespace Kata3.Launcher.Core.Tools;

public class MinecraftDownloader
{
    /// <summary>
    /// 初始化下载器默认配置
    /// </summary>
    public MinecraftDownloader()
    {
        var httpDownloader = new HttpDownloader();
        
        _versionParser = new VersionParser();
        _versionManager = new VersionManager(httpDownloader, _versionParser);
    }
    
    private readonly VersionParser _versionParser;
    private readonly VersionManager _versionManager;
    
    /// <summary>
    /// 下载客户端
    /// </summary>
    /// <param name="minecraftRoot">Minecraft 根目录</param>
    /// <param name="versionId">版本 ID</param>
    /// <returns>版本元数据</returns>
    public async Task<VersionMeta> DownloaderMinecraftVersionAsync(string minecraftRoot, string versionId)
    {
        // 检查（避免覆盖）
        if (Directory.Exists($@"{minecraftRoot}\versions\{versionId}"))
        {
            return null;
        }
        else
        {
            return await _versionManager.EnsureVersionIntegrityAsync(minecraftRoot, versionId);
        }
    }
    
    /// <summary>
    /// 下载客户端，支持自定义名称
    /// </summary>
    /// <param name="minecraftRoot">Minecraft 根目录</param>
    /// <param name="versionId">版本 ID</param>
    /// <param name="versionName">实例名称</param>
    /// <returns>版本元数据</returns>
    public async Task<VersionMeta> DownloaderMinecraftVersionAsync(string minecraftRoot, string versionId, string? versionName)
    {
        if (versionName == null)
        {
            // 检查（避免覆盖）
            if (Directory.Exists($@"{minecraftRoot}\versions\{versionId}"))
            {
                return null;
            }
            else
            {
                return await _versionManager.EnsureVersionIntegrityAsync(minecraftRoot, versionId, versionId);
            }
        }
        else
        {
            // 检查（避免覆盖）
            if (Directory.Exists($@"{minecraftRoot}\versions\{versionName}"))
            {
                return null;
            }
            else
            {
                return await _versionManager.EnsureVersionIntegrityAsync(minecraftRoot, versionId, versionName);
            }
        }
    }
}