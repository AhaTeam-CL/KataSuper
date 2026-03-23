namespace Kata3.Launcher.Core.Exceptions;

/// <summary>
/// 启动相关异常
/// </summary>
public sealed class LaunchException : LauncherException
{
    private LaunchException(string errorCode, string message) : base(errorCode, message)
    {
    }

    private LaunchException(string errorCode, string message, Exception innerException) 
        : base(errorCode, message, innerException)
    {
    }

    /// <summary>
    /// Java 可执行文件未找到
    /// </summary>
    public static LaunchException JavaNotFound(string javaPath) => new(
        "JAVA_NOT_FOUND",
        $"'Java 可执行文件未找到：{javaPath}\n请检查 Java 是否正确安装并配置"
    );

    /// <summary>
    /// 启动参数无效
    /// </summary>
    public static LaunchException InvalidOptions(string message) => new(
        "LAUNCH_INVALID_OPTIONS",
        $"启动参数无效：{message}"
    );

    /// <summary>
    /// 启动过程失败
    /// </summary>
    public static LaunchException ProcessStartFailed(string javaPath, Exception innerException) => new(
        "LAUNCH_PROCESS_START_FAILED",
        $"启动 Minecraft 进程失败：{javaPath}",
        innerException
    );

    /// <summary>
    /// 工作目录不存在
    /// </summary>
    public static LaunchException WorkingDirectoryNotFound(string path) => new(
        "LAUNCH_WORKING_DIR_NOT_FOUND",
        $"工作目录不存在：{path}"
    );
}
