using System.IO.Compression;
using Kata3.Launcher.Core.Exceptions;
using Kata3.Launcher.Core.Models.Minecraft;
using Kata3.Launcher.Core.Utilities;

namespace Kata3.Launcher.Core.Services.Library;

/// <summary>
/// 原生库提取器
/// </summary>
public class NativeExtractor
{
    private readonly OsHelper _osHelper;

    public NativeExtractor(OsHelper osHelper)
    {
        _osHelper = osHelper;
    }

    /// <summary>
    /// 异步提取原生库文件
    /// </summary>
    /// <param name="minecraftRoot">Minecraft 根目录</param>
    /// <param name="versionId">版本ID</param>
    /// <param name="version">版本元数据</param>
    /// <param name="useIsolation">是否使用隔离目录</param>
    /// <returns>原生库目录路径</returns>
    /// <exception cref="LibraryException">当提取失败时抛出</exception>
    public async Task<string> ExtractAsync(string minecraftRoot, string versionId, VersionMeta version, bool useIsolation = true)
    {
        if (string.IsNullOrWhiteSpace(minecraftRoot))
            throw new ArgumentException("Minecraft 根目录不能为空", nameof(minecraftRoot));
        
        if (string.IsNullOrWhiteSpace(versionId))
            throw new ArgumentException("版本ID不能为空", nameof(versionId));
        
        if (version == null)
            throw new ArgumentNullException(nameof(version));

        string baseDir = useIsolation
            ? Path.Combine(minecraftRoot, "versions", versionId, "natives")
            : Path.Combine(Path.GetTempPath(), "kata3_natives", versionId);

        try
        {
            Directory.CreateDirectory(baseDir);

            var nativeLibs = version.Libraries.Where(l => l.Natives != null && l.Natives.Count > 0);
            foreach (var lib in nativeLibs)
            {
                string classifier = GetNativeClassifier(lib.Natives);
                if (string.IsNullOrEmpty(classifier)) continue;

                if (lib.Downloads?.Classifiers?.TryGetValue(classifier, out var artifact) != true)
                    continue;

                string jarPath = Path.Combine(minecraftRoot, "libraries", artifact.Path);
                if (!File.Exists(jarPath))
                    throw LibraryException.NotFound(jarPath);

                await ExtractNativeFiles(jarPath, baseDir, lib.Extract?.Exclude);
            }

            return baseDir;
        }
        catch (Exception ex) when (ex is not LibraryException)
        {
            throw LibraryException.ExtractFailed($"{minecraftRoot}/{versionId}", ex);
        }
    }

    /// <summary>
    /// 获取原生库分类器
    /// </summary>
    private string GetNativeClassifier(Dictionary<string, string> natives)
    {
        string osName = _osHelper.CurrentOs.ToString().ToLowerInvariant();
        return natives.TryGetValue(osName, out var classifier) ? classifier : null;
    }

    /// <summary>
    /// 从 JAR 文件中提取原生文件
    /// </summary>
    private async Task ExtractNativeFiles(string jarPath, string targetDir, List<string> excludePatterns)
    {
        try
        {
            using var archive = ZipFile.OpenRead(jarPath);
            foreach (var entry in archive.Entries)
            {
                if (ShouldExtract(entry, excludePatterns))
                {
                    string destFile = Path.Combine(targetDir, Path.GetFileName(entry.Name));
                    if (!File.Exists(destFile))
                    {
                        entry.ExtractToFile(destFile, overwrite: true);
                    }
                }
            }
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            throw LibraryException.ExtractFailed(jarPath, ex);
        }
    }

    /// <summary>
    /// 判断是否应该提取该文件
    /// </summary>
    private static bool ShouldExtract(ZipArchiveEntry entry, List<string> excludePatterns)
    {
        if (string.IsNullOrEmpty(entry.Name)) return false;
        string ext = Path.GetExtension(entry.Name).ToLowerInvariant();
        if (ext != ".dll" && ext != ".so" && ext != ".dylib") return false;

        if (excludePatterns != null)
        {
            foreach (var pattern in excludePatterns)
            {
                if (entry.Name.Contains(pattern)) return false;
            }
        }
        return true;
    }
}