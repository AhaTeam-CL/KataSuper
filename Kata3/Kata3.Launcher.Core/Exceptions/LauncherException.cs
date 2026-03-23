namespace Kata3.Launcher.Core.Exceptions;

/// <summary>
/// Kata3 启动器基础异常类
/// </summary>
public class LauncherException : Exception
{
    public string? ErrorCode { get; }

    protected LauncherException(string errorCode, string message) : base(message)
    {
        ErrorCode = errorCode;
    }

    protected LauncherException(string errorCode, string message, Exception innerException) 
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}
