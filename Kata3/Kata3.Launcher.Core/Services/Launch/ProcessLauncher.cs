using System.Diagnostics;
using Kata3.Launcher.Core.Exceptions;
using Kata3.Launcher.Core.Models.Launch;

namespace Kata3.Launcher.Core.Services.Launch;

/// <summary>
/// 进程启动器
/// </summary>
public class ProcessLauncher
{
    /// <summary>
    /// 启动 Minecraft 进程
    /// </summary>
    /// <param name="javaPath">Java 可执行文件路径</param>
    /// <param name="jvmArgs">JVM 参数</param>
    /// <param name="gameArgs">游戏参数</param>
    /// <param name="options">启动选项</param>
    /// <returns>已启动的进程</returns>
    /// <exception cref="LaunchException">当启动失败时抛出</exception>
    public Process Start(string javaPath, List<string> jvmArgs, List<string> gameArgs, LaunchOptions options)
    {
        // 验证 Java 路径
        if (string.IsNullOrWhiteSpace(javaPath))
            throw LaunchException.InvalidOptions("Java 路径不能为空");
        
        if (!File.Exists(javaPath))
            throw LaunchException.JavaNotFound(javaPath);
        
        // 验证工作目录
        if (!string.IsNullOrEmpty(options.WorkingDirectory) && !Directory.Exists(options.WorkingDirectory))
            throw LaunchException.WorkingDirectoryNotFound(options.WorkingDirectory);

        var arguments = string.Join(" ", jvmArgs.Concat(gameArgs));
        
        var psi = new ProcessStartInfo
        {
            FileName = javaPath,
            Arguments = arguments,
            WorkingDirectory = options.WorkingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = options.RedirectOutput,
            RedirectStandardError = options.RedirectOutput
        };

        var process = new Process { StartInfo = psi, EnableRaisingEvents = true };

        if (options.RedirectOutput)
        {
            process.OutputDataReceived += (s, e) => options.OutputHandler?.Invoke(e.Data);
            process.ErrorDataReceived += (s, e) => options.OutputHandler?.Invoke(e.Data);
        }

        try
        {
            process.Start();
        }
        catch (Exception ex)
        {
            throw LaunchException.ProcessStartFailed(javaPath, ex);
        }

        
        if (options.RedirectOutput)
        {
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
        }

        return process;
    }
}