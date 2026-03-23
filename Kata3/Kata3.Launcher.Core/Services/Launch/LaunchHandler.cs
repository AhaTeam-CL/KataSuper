using Kata3.Launcher.Core.Exceptions;
using Kata3.Launcher.Core.Models.Launch;
using Kata3.Launcher.Core.Services.Asset;
using Kata3.Launcher.Core.Services.Library;
using Kata3.Launcher.Core.Services.Version;

namespace Kata3.Launcher.Core.Services.Launch;

/// <summary>
/// 启动处理器
/// </summary>
public class LaunchHandler
{
    private readonly VersionParser _versionParser;
    private readonly LibraryResolver _libraryResolver;
    private readonly LibraryDownloader _libraryDownloader;
    private readonly NativeExtractor _nativeExtractor;
    private readonly AssetManager _assetManager;
    private readonly ClassPathBuilder _classPathBuilder;
    private readonly ArgumentBuilder _argumentBuilder;
    private readonly ProcessLauncher _processLauncher;

    public LaunchHandler(
        VersionParser versionParser,
        LibraryResolver libraryResolver,
        LibraryDownloader libraryDownloader,
        NativeExtractor nativeExtractor,
        AssetManager assetManager,
        ClassPathBuilder classPathBuilder,
        ArgumentBuilder argumentBuilder,
        ProcessLauncher processLauncher)
    {
        _versionParser = versionParser;
        _libraryResolver = libraryResolver;
        _libraryDownloader = libraryDownloader;
        _nativeExtractor = nativeExtractor;
        _assetManager = assetManager;
        _classPathBuilder = classPathBuilder;
        _argumentBuilder = argumentBuilder;
        _processLauncher = processLauncher;
    }

    /// <summary>
    /// 异步启动 Minecraft
    /// </summary>
    /// <param name="options">启动选项</param>
    /// <param name="assetProgress">资源下载进度回调</param>
    /// <returns>启动结果</returns>
    public async Task<LaunchResult> LaunchAsync(LaunchOptions options, IProgress<AssetDownloadProgress>? assetProgress = null)
    {
        try
        {
            // 验证启动选项
            ValidateLaunchOptions(options);

            string versionJsonPath = Path.Combine(options.MinecraftRoot, "versions", options.VersionName, $"{options.VersionName}.json");
            
            // 解析版本配置
            var version = await _versionParser.ParseAsync(versionJsonPath);

            // 处理缺失的库文件
            var missingLibs = _libraryResolver.GetMissingLibraries(options.MinecraftRoot, version);
            if (missingLibs.Any())
            {
                await _libraryDownloader.DownloadLibrariesAsync(missingLibs, options.MinecraftRoot);
            }

            // 确保资源文件完整
            await _assetManager.EnsureAssetsAsync(options.MinecraftRoot, version, assetProgress);

            // 提取原生库
            string nativesDir = await _nativeExtractor.ExtractAsync(options.MinecraftRoot, options.VersionName, version, options.UseVersionIsolation);

            // 构建类路径
            string classPath = _classPathBuilder.Build(options.MinecraftRoot, version, options.VersionName);

            // 构建启动参数
            var (jvmArgs, gameArgs) = _argumentBuilder.Build(options, version, classPath, nativesDir);

            // 启动进程
            var process = _processLauncher.Start(options.JavaPath, jvmArgs, gameArgs, options);

            return new LaunchResult { Process = process, Success = true };
        }
        catch (VersionException ex)
        {
            return new LaunchResult { Success = false, Error = ex.Message, ErrorCode = ex.ErrorCode };
        }
        catch (LibraryException ex)
        {
            return new LaunchResult { Success = false, Error = ex.Message, ErrorCode = ex.ErrorCode };
        }
        catch (AssetException ex)
        {
            return new LaunchResult { Success = false, Error = ex.Message, ErrorCode = ex.ErrorCode };
        }
        catch (LaunchException ex)
        {
            return new LaunchResult { Success = false, Error = ex.Message, ErrorCode = ex.ErrorCode };
        }
        catch (Exception ex)
        {
            return new LaunchResult { Success = false, Error = $"未知错误：{ex.Message}", ErrorCode = "UNKNOWN_ERROR" };
        }
    }

    /// <summary>
    /// 验证启动选项的有效性
    /// </summary>
    private static void ValidateLaunchOptions(LaunchOptions options)
    {
        if (string.IsNullOrWhiteSpace(options?.MinecraftRoot))
            throw LaunchException.InvalidOptions("Minecraft 根目录不能为空");
        
        if (string.IsNullOrWhiteSpace(options.VersionName))
            throw LaunchException.InvalidOptions("版本名称不能为空");
        
        if (string.IsNullOrWhiteSpace(options.JavaPath))
            throw LaunchException.InvalidOptions("Java 路径不能为空");
        
        if (!Directory.Exists(options.MinecraftRoot))
            throw LaunchException.WorkingDirectoryNotFound(options.MinecraftRoot);
        
        if (!File.Exists(options.JavaPath))
            throw LaunchException.JavaNotFound(options.JavaPath);
        
        if (!string.IsNullOrEmpty(options.WorkingDirectory) && !Directory.Exists(options.WorkingDirectory))
            throw LaunchException.WorkingDirectoryNotFound(options.WorkingDirectory);
    }
}