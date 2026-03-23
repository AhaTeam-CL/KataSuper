using System.Diagnostics;

namespace Kata3.Launcher.Core.Models.Launch;

/// <summary>
/// 启动结果
/// </summary>
public class LaunchResult
{
    /// <summary>
    /// 是否成功启动
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 启动的进程（仅当成功时）
    /// </summary>
    public Process? Process { get; set; }

    /// <summary>
    /// 错误信息（仅当失败时）
    /// </summary>
    public string? Error { get; set; }

    /// <summary>
    /// 错误代码（用于程序化处理）
    /// </summary>
    public string? ErrorCode { get; set; }
}