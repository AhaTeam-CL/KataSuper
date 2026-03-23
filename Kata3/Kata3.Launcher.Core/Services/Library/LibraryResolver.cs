using Kata3.Launcher.Core.Exceptions;
using Kata3.Launcher.Core.Models.Minecraft;
using Kata3.Launcher.Core.Utilities;
using MinecraftLibrary = Kata3.Launcher.Core.Models.Minecraft.Library; // 别名

namespace Kata3.Launcher.Core.Services.Library;

/// <summary>
/// 库文件解析器
/// </summary>
public class LibraryResolver
{
    private readonly OsHelper _osHelper;

    public LibraryResolver(OsHelper osHelper)
    {
        _osHelper = osHelper;
    }

    /// <summary>
    /// 获取缺失的库文件列表
    /// </summary>
    /// <param name="minecraftRoot">Minecraft 根目录</param>
    /// <param name="version">版本元数据</param>
    /// <returns>缺失的库文件列表</returns>
    public List<Artifact> GetMissingLibraries(string minecraftRoot, VersionMeta version)
    {
        if (string.IsNullOrWhiteSpace(minecraftRoot))
            throw new ArgumentException("Minecraft 根目录不能为空", nameof(minecraftRoot));
        
        if (version == null)
            throw new ArgumentNullException(nameof(version));

        var missing = new List<Artifact>();

        foreach (var lib in version.Libraries) // lib 类型为 MinecraftLibrary
        {
            if (!IsLibraryApplicable(lib))
                continue;

            if (lib.Downloads?.Artifact != null)
            {
                string path = Path.Combine(minecraftRoot, "libraries", lib.Downloads.Artifact.Path);
                if (!File.Exists(path) || new FileInfo(path).Length != lib.Downloads.Artifact.Size)
                    missing.Add(lib.Downloads.Artifact);
            }

            if (lib.Natives != null)
            {
                string classifier = GetNativeClassifier(lib.Natives);
                if (!string.IsNullOrEmpty(classifier) && lib.Downloads?.Classifiers?.TryGetValue(classifier, out var nativeArtifact) == true)
                {
                    string path = Path.Combine(minecraftRoot, "libraries", nativeArtifact.Path);
                    if (!File.Exists(path) || new FileInfo(path).Length != nativeArtifact.Size)
                        missing.Add(nativeArtifact);
                }
            }
        }

        return missing;
    }

    /// <summary>
    /// 判断库是否适用于当前环境
    /// </summary>
    private bool IsLibraryApplicable(MinecraftLibrary lib)
    {
        if (lib.Rules == null || lib.Rules.Count == 0)
            return true;

        bool allowed = false;
        foreach (var rule in lib.Rules)
        {
            if (!RuleSatisfied(rule))
                continue;

            if (rule.Action.Equals("allow", StringComparison.OrdinalIgnoreCase))
                allowed = true;
            else if (rule.Action.Equals("disallow", StringComparison.OrdinalIgnoreCase))
                allowed = false;
        }
        return allowed;
    }

    /// <summary>
    /// 判断规则是否满足
    /// </summary>
    private bool RuleSatisfied(Rule rule)
    {
        if (rule.Os != null)
        {
            if (!_osHelper.Matches(rule.Os.Name, rule.Os.Version, rule.Os.Arch))
                return false;
        }
        return true;
    }

    /// <summary>
    /// 获取原生库分类器
    /// </summary>
    private string? GetNativeClassifier(Dictionary<string, string> natives)
    {
        string osName = _osHelper.CurrentOs.ToString().ToLowerInvariant();
        return natives.TryGetValue(osName, out var classifier) ? classifier : null;
    }
}