using System.Text.RegularExpressions;

namespace Kata3.Launcher.Core.Services.Error;

/// <summary>
/// 游戏错误分析器，用于解析和识别Minecraft日志中的常见错误模式
/// </summary>
public class ErrorAnalyzer
{
    /// <summary>
    /// 分析游戏日志内容，识别常见的错误模式
    /// </summary>
    /// <param name="logContent">完整的日志内容</param>
    /// <returns>错误分析结果列表</returns>
    public List<ErrorAnalysisResult> Analyze(string logContent)
    {
        var results = new List<ErrorAnalysisResult>();
    
        // Java版本不兼容
        if (Regex.IsMatch(logContent, "(Java version|java.lang.UnsupportedClassVersionError)", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "JAVA_VERSION_INCOMPATIBLE",
                "检测到Java版本不兼容问题。请确保使用与游戏版本匹配的Java版本。",
                "检查并安装正确的Java版本，建议使用Java 17或Java 21。"
            ));
        }
    
        // 内存不足
        if (Regex.IsMatch(logContent, "java.lang.OutOfMemoryError", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "OUT_OF_MEMORY",
                "游戏因内存不足而崩溃。当前分配的内存不足以运行游戏。",
                "在启动器设置中增加最大内存分配，建议至少4GB（4096MB）以上。"
            ));
        }
    
        // 认证失败
        if (Regex.IsMatch(logContent, "Failed to verify authentication|InvalidCredentialsException", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "AUTHENTICATION_FAILED",
                "账户认证失败。无法验证您的Mojang/Microsoft账户信息。",
                "尝试重新登录您的账户，或检查网络连接是否正常。如果问题持续，请等待一段时间后重试。"
            ));
        }
    
        // 图形驱动问题
        if (Regex.IsMatch(logContent, "LWJGL|OpenGL|graphics driver", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "GRAPHICS_DRIVER_ISSUE",
                "检测到图形驱动程序问题。这可能导致游戏无法正常启动或显示异常。",
                "更新您的显卡驱动程序到最新版本，或尝试在启动参数中添加 '-Dfml.ignoreInvalidMinecraftCertificates=true -Dfml.ignorePatchDiscrepancies=true'。"
            ));
        }
    
        // 文件损坏
        if (Regex.IsMatch(logContent, "Corrupted|invalid chunk header|failed to load chunk", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "WORLD_CORRUPTION",
                "检测到世界文件可能已损坏。这可能导致游戏崩溃或数据丢失。",
                "备份您的世界文件，并尝试使用游戏内的修复工具或从备份恢复。"
            ));
        }
            
        // 崩溃报告
        if (Regex.IsMatch(logContent, "---- Minecraft Crash Report ----", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "CRASH_REPORT_FOUND",
                "发现游戏崩溃报告。游戏在启动过程中遇到了严重问题导致崩溃。",
                "查看完整的崩溃报告以确定具体原因，通常位于logs目录下的crash-reports子目录中。"
            ));
        }
            
        // 资源包问题
        if (Regex.IsMatch(logContent, "ResourcePack|texture pack", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "RESOURCE_PACK_ISSUE",
                "资源包加载出现问题。这可能导致游戏界面异常或性能下降。",
                "尝试禁用所有自定义资源包，然后逐个启用以确定是哪个资源包导致的问题。"
            ));
        }
            
        // 模组加载失败
        if (Regex.IsMatch(logContent, "Mod|Forge|Fabric|loader", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "MOD_LOAD_FAILURE",
                "模组加载失败。某些模组可能与当前游戏版本不兼容。",
                "检查模组版本是否与游戏版本匹配，移除或更新不兼容的模组。如果是Forge/Fabric环境，请确保核心加载器版本正确。"
            ));
        }
            
        // 网络连接问题
        if (Regex.IsMatch(logContent, "Connection refused|Network|timeout|disconnect", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "NETWORK_CONNECTIVITY_ISSUE",
                "网络连接问题。无法连接到服务器或互联网服务。",
                "检查您的网络连接是否正常，防火墙或杀毒软件是否阻止了游戏。对于在线功能，确保Mojang/Microsoft服务状态正常。"
            ));
        }
            
        // JVM参数问题
        if (Regex.IsMatch(logContent, "Unrecognized option|Unknown argument", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "JVM_ARGUMENTS_ISSUE",
                "JVM启动参数存在问题。某些参数可能不被当前Java版本支持。",
                "检查启动参数配置，移除或替换不被支持的JVM参数。可以尝试使用默认参数启动游戏。"
            ));
        }
            
        // 字体渲染问题
        if (Regex.IsMatch(logContent, "font|text rendering|glyph", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "FONT_RENDERING_ISSUE",
                "字体渲染出现问题。这可能导致游戏内文字显示为方块或乱码。",
                "尝试更改游戏语言设置，或安装缺失的字体文件。在某些情况下，更新显卡驱动可以解决此问题。"
            ));
        }
    
        // 默认情况：未识别的严重错误
        if (!results.Any() && Regex.IsMatch(logContent, "ERROR|Exception", RegexOptions.IgnoreCase))
        {
            results.Add(new ErrorAnalysisResult(
                "UNKNOWN_ERROR",
                "检测到未知错误。日志中包含错误信息但未能识别具体类型。",
                "查看完整日志以获取更多详细信息，或联系技术支持提供完整的日志文件。"
            ));
        }
    
        return results;
    }
}

/// <summary>
/// 错误分析结果
/// </summary>
public class ErrorAnalysisResult
{
    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; }

    /// <summary>
    /// 错误描述
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// 解决方案建议
    /// </summary>
    public string Solution { get; }

    public ErrorAnalysisResult(string errorCode, string description, string solution)
    {
        ErrorCode = errorCode;
        Description = description;
        Solution = solution;
    }
}