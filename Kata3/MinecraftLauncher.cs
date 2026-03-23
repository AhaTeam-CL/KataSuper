using Kata3.Launcher.Core.Models.Launch;
using Kata3.Launcher.Core.Models.Auth;
using Kata3.Launcher.Core.Models.Launch;
using Kata3.Launcher.Core.Models.Minecraft;
using Kata3.Launcher.Core.Services.Asset;
using Kata3.Launcher.Core.Services.Auth;
using Kata3.Launcher.Core.Services.Launch;
using Kata3.Launcher.Core.Services.Library;
using Kata3.Launcher.Core.Services.Version;
using Kata3.Launcher.Core.Utilities;
using Kata3.Launcher.Core.Services.Error;
using Kata3.Launcher.Core.Tools;

namespace Kata3.Launcher.Core;

public class MinecraftLauncher
{
    private readonly LaunchHandler _launchHandler;
    private readonly VersionManager _versionManager;
    private readonly VersionParser _versionParser;
    private MicrosoftAuthenticator? _microsoftAuthenticator;
    private readonly ErrorAnalyzer _errorAnalyzer;
    private readonly LogPathResolver _logPathResolver;

    public MinecraftLauncher()
    {
        var osHelper = new OsHelper();
        var httpDownloader = new HttpDownloader();
            
        _versionParser = new VersionParser();
        _versionManager = new VersionManager(httpDownloader, _versionParser);
    
        var libraryResolver = new LibraryResolver(osHelper);
        var libraryDownloader = new LibraryDownloader(httpDownloader);
        var nativeExtractor = new NativeExtractor(osHelper);
            
        var assetIndexLoader = new AssetIndexLoader(httpDownloader);
        var assetDownloader = new AssetDownloader(httpDownloader, maxConcurrency: 16);
        var assetManager = new AssetManager(assetIndexLoader, assetDownloader);
    
        var classPathBuilder = new ClassPathBuilder(osHelper);
        var argumentBuilder = new ArgumentBuilder(osHelper);
        var processLauncher = new ProcessLauncher();
    
        _launchHandler = new LaunchHandler(
            _versionParser,
            libraryResolver,
            libraryDownloader,
            nativeExtractor,
            assetManager,
            classPathBuilder,
            argumentBuilder,
            processLauncher);
            
        _errorAnalyzer = new ErrorAnalyzer();
        _logPathResolver = new LogPathResolver();
    }

    /// <summary>
    /// 启动 Minecraft 游戏
    /// </summary>
    /// <param name="options">启动选项</param>
    /// <param name="assetProgress">资源下载进度回调</param>
    /// <returns>启动结果，包含错误分析信息</returns>
    public async Task<LaunchResult> LaunchAsync(LaunchOptions options, IProgress<AssetDownloadProgress>? assetProgress = null)
    {
        if (!Directory.Exists(options.WorkingDirectory))
            Directory.CreateDirectory(options.WorkingDirectory);
        
        // 检查 Java 运行时环境
        var javaVersion = Java.GetJavaVersion(options.JavaPath);
        if (javaVersion == null)
        {
            return new LaunchResult 
            { 
                Success = false, 
                Error = "无法检测 Java 运行时环境。请确保已正确安装 Java 并配置环境变量。\n建议：使用 Java 17 或 Java 21（推荐 LTS 版本）"
            };
        }
            
        // 验证 Java 版本兼容性
        try
        {
            if (!Java.IsJavaCompatible(javaVersion, options.VersionName))
            {
                string requiredJava = GetRequiredJavaVersion(options.VersionName);
                return new LaunchResult 
                { 
                    Success = false, 
                    Error = $"Java 版本不兼容！当前版本：Java {javaVersion.MajorVersion}，需要：{requiredJava}\n\n[智能分析] 检测到 Java 版本不匹配问题。\n建议：安装并使用正确的 Java 版本。Minecraft 1.18-1.20 需要 Java 17，1.21+ 需要 Java 21。"
                };
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[JavaChecker] 版本兼容性检查失败：{ex.Message}");
        }
        
        // 确保游戏版本完整性
        await _versionManager.EnsureVersionIntegrityAsync(options.MinecraftRoot, options.VersionName);
        
        var result = await _launchHandler.LaunchAsync(options, assetProgress);
                
        // 如果启动失败，尝试分析日志以提供更详细的错误信息
        if (!result.Success && _logPathResolver.HasLogs(options.MinecraftRoot))
        {
            try
            {
                var logPath = _logPathResolver.GetMainLogPath(options.MinecraftRoot);
                if (File.Exists(logPath))
                {
                    var logContent = await File.ReadAllTextAsync(logPath);
                    var analysisResults = _errorAnalyzer.Analyze(logContent);
                            
                    if (analysisResults.Any())
                    {
                        // 将最相关的错误分析结果合并到返回的错误信息中
                        var primaryError = analysisResults.First();
                        result.Error += $"\n\n[智能分析] {primaryError.Description}\n建议：{primaryError.Solution}";
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录分析过程中的错误，但不影响主流程
                Console.WriteLine($"[ErrorAnalyzer] 日志分析过程中发生错误：{ex.Message}");
            }
        }
                
        return result;
    }
        
    /// <summary>
    /// 获取指定 Minecraft 版本所需的 Java 版本
    /// </summary>
    private static string GetRequiredJavaVersion(string minecraftVersion)
    {
        if (minecraftVersion.StartsWith("1.16") || minecraftVersion.StartsWith("1.15") || 
            minecraftVersion.StartsWith("1.14") || minecraftVersion.StartsWith("1.13") ||
            minecraftVersion.StartsWith("1.12") || minecraftVersion.StartsWith("1.11") ||
            minecraftVersion.StartsWith("1.10") || minecraftVersion.StartsWith("1.9") ||
            minecraftVersion.StartsWith("1.8"))
        {
            return "Java 8";
        }
        else if (minecraftVersion.StartsWith("1.17"))
        {
            return "Java 16+";
        }
        else if (minecraftVersion.StartsWith("1.18") || minecraftVersion.StartsWith("1.19") || 
                 minecraftVersion.StartsWith("1.20"))
        {
            return "Java 17+";
        }
        else if (minecraftVersion.StartsWith("1.21"))
        {
            return "Java 21+";
        }
            
        return "Java 17+ (推荐)";
    }
    
    /// <summary>
    /// 使用 Microsoft 账户认证并获取用户信息
    /// </summary>
    /// <param name="redirectUrl">包含授权码的重定向 URL</param>
    /// <returns>认证后的用户账户</returns>
    public async Task<RootAccount> AuthenticateWithMicrosoftAsync(string redirectUrl)
    {
        // 初始化 MicrosoftAuthenticator（如果尚未初始化）
        if (_microsoftAuthenticator == null)
        {
            var httpClient = new HttpClient();
            _microsoftAuthenticator = new MicrosoftAuthenticator(httpClient);
        }

        // 调用 MicrosoftAuthenticator 处理重定向 URL 并完成认证流程
        return await _microsoftAuthenticator.AuthenticateAsync();
    }

    /// <summary>
    /// 仅检查并补全游戏文件，不启动游戏
    /// </summary>
    /// <param name="minecraftRoot">Minecraft 根目录</param>
    /// <param name="versionId">版本 ID</param>
    /// <returns>版本元数据</returns>
    public async Task<VersionMeta> EnsureGameIntegrityAsync(string minecraftRoot, string versionId)
    {
        return await _versionManager.EnsureVersionIntegrityAsync(minecraftRoot, versionId);
    }
}
