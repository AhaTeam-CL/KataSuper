using System.IO;

namespace Kata3.Launcher.Core.Services.Error;

/// <summary>
/// 日志路径解析器，用于确定Minecraft日志文件的位置
/// </summary>
public class LogPathResolver
{
    /// <summary>
    /// 获取游戏主日志文件的路径
    /// </summary>
    /// <param name="minecraftRoot">Minecraft根目录</param>
    /// <returns>日志文件路径</returns>
    public string GetMainLogPath(string minecraftRoot)
    {
        return Path.Combine(minecraftRoot, "logs", "latest.log");
    }

    /// <summary>
    /// 获取特定会话的日志文件路径
    /// </summary>
    /// <param name="minecraftRoot">Minecraft根目录</param>
    /// <param name="sessionId">会话ID</param>
    /// <returns>日志文件路径</returns>
    public string GetSessionLogPath(string minecraftRoot, string sessionId)
    {
        return Path.Combine(minecraftRoot, "logs", $"{sessionId}.log");
    }

    /// <summary>
    /// 检查日志文件是否存在
    /// </summary>
    /// <param name="minecraftRoot">Minecraft根目录</param>
    /// <returns>是否存在日志文件</returns>
    public bool HasLogs(string minecraftRoot)
    {
        var logDir = Path.Combine(minecraftRoot, "logs");
        return Directory.Exists(logDir) && Directory.GetFiles(logDir, "*.log").Any();
    }
}