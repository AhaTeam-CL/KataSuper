using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace Kata3.Launcher.Core.Tools;

public static class Java
{
    public static List<string> GetJavaPaths()
    {
        var javaPaths = new List<string>();

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c where java",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8 // 或根据系统编码调整
            };

            using (var process = Process.Start(startInfo))
            {
                // 读取所有输出行
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                // 命令执行成功且输出不为空
                if (process.ExitCode == 0 && !string.IsNullOrWhiteSpace(output))
                {
                    // 按换行符分割，移除空行
                    var lines = output.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var line in lines)
                    {
                        string path = line.Trim();
                        // 可选验证文件是否存在（where 返回的通常是有效路径，但可增加健壮性）
                        if (!string.IsNullOrEmpty(path) && File.Exists(path))
                        {
                            javaPaths.Add(path);
                        }
                    }
                }
                // 可根据需要记录错误（如 error 变量）
            }
        }
        catch (Exception ex)
        {
            // 异常处理（例如记录日志）
            // Console.WriteLine($"获取 Java 路径时出错：{ex.Message}");
        }

        return javaPaths;
    }

    /// <summary>
    /// 获取 Java 版本信息
    /// </summary>
    /// <param name="javaPath">Java 可执行文件路径</param>
    /// <returns>Java 版本信息对象</returns>
    public static JavaVersionInfo? GetJavaVersion(string javaPath = "java")
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = javaPath,
                Arguments = "-version",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8
            };

            using (var process = Process.Start(startInfo))
            {
                string output = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (process.ExitCode == 0)
                {
                    return ParseJavaVersion(output);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取 Java 版本失败：{ex.Message}");
        }

        return null;
    }

    /// <summary>
    /// 解析 Java 版本输出
    /// </summary>
    private static JavaVersionInfo? ParseJavaVersion(string versionOutput)
    {
        // 匹配格式：java version "21.0.10" 2026-01-20 LTS
        var match = Regex.Match(versionOutput, @"java version ""([^""]+)""");
        if (!match.Success)
            return null;
    
        string versionString = match.Groups[1].Value;
        int majorVersion = ParseMajorVersion(versionString);
    
        bool isLTS = versionOutput.Contains("LTS", StringComparison.OrdinalIgnoreCase);
        string vendor = ExtractVendor(versionOutput);
    
        return new JavaVersionInfo
        {
            VersionString = versionString,
            MajorVersion = majorVersion,
            IsLTS = isLTS,
            Vendor = vendor,
            FullOutput = versionOutput
        };
    }

    /// <summary>
    /// 解析主版本号
    /// </summary>
    private static int ParseMajorVersion(string versionString)
    {
        // 处理不同格式：1.8.0_xxx -> 8, 11.0.1 -> 11, 21.0.10 -> 21
        if (versionString.StartsWith("1."))
        {
            // 旧格式：1.8.0_291
            var parts = versionString.Split('.');
            if (parts.Length > 1 && int.TryParse(parts[1], out int oldVersion))
                return oldVersion;
        }
        else
        {
            // 新格式：11.0.1, 21.0.10
            var parts = versionString.Split('.');
            if (parts.Length > 0 && int.TryParse(parts[0], out int newVersion))
                return newVersion;
        }

        return 0;
    }

    /// <summary>
    /// 提取供应商信息
    /// </summary>
    private static string ExtractVendor(string versionOutput)
    {
        // 尝试从输出中提取供应商名称
        if (versionOutput.Contains("Oracle Corporation", StringComparison.OrdinalIgnoreCase))
            return "Oracle";
        if (versionOutput.Contains("OpenJDK", StringComparison.OrdinalIgnoreCase))
            return "OpenJDK";
        if (versionOutput.Contains("Microsoft", StringComparison.OrdinalIgnoreCase))
            return "Microsoft";
        if (versionOutput.Contains("Adoptium", StringComparison.OrdinalIgnoreCase))
            return "Adoptium";
        if (versionOutput.Contains("Amazon", StringComparison.OrdinalIgnoreCase))
            return "Amazon Corretto";
        
        return "Unknown";
    }

    /// <summary>
    /// 检查 Java 是否满足 Minecraft 版本要求
    /// </summary>
    /// <param name="javaVersion">Java 版本信息</param>
    /// <param name="minecraftVersion">Minecraft 版本</param>
    /// <returns>是否兼容</returns>
    public static bool IsJavaCompatible(JavaVersionInfo javaVersion, string minecraftVersion)
    {
        // Minecraft 版本与 Java 版本对应关系
        // 1.16.x 及以下 -> Java 8
        // 1.17.x -> Java 16
        // 1.18.x - 1.20.x -> Java 17
        // 1.21.x+ -> Java 21
        
        if (minecraftVersion.StartsWith("1.16") || minecraftVersion.StartsWith("1.15") || 
            minecraftVersion.StartsWith("1.14") || minecraftVersion.StartsWith("1.13") ||
            minecraftVersion.StartsWith("1.12") || minecraftVersion.StartsWith("1.11") ||
            minecraftVersion.StartsWith("1.10") || minecraftVersion.StartsWith("1.9") ||
            minecraftVersion.StartsWith("1.8"))
        {
            return javaVersion.MajorVersion == 8;
        }
        else if (minecraftVersion.StartsWith("1.17"))
        {
            return javaVersion.MajorVersion >= 16;
        }
        else if (minecraftVersion.StartsWith("1.18") || minecraftVersion.StartsWith("1.19") || 
                 minecraftVersion.StartsWith("1.20"))
        {
            return javaVersion.MajorVersion >= 17;
        }
        else if (minecraftVersion.StartsWith("1.21"))
        {
            return javaVersion.MajorVersion >= 21;
        }
        
        // 未知版本，假设需要 Java 17+
        return javaVersion.MajorVersion >= 17;
    }

    /// <summary>
    /// 扫描常见安装目录查找 Java
    /// </summary>
    /// <returns>Java 安装路径列表</returns>
    public static List<string> ScanJavaInstallations()
    {
        var installations = new List<string>();
        var possiblePaths = new List<string>
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Java"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Java"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Temurin"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Eclipse Adoptium"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Oracle"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Amazon Corretto")
        };

        foreach (var basePath in possiblePaths)
        {
            if (Directory.Exists(basePath))
            {
                foreach (var dir in Directory.GetDirectories(basePath))
                {
                    string javaExe = Path.Combine(dir, "bin", "java.exe");
                    if (File.Exists(javaExe))
                    {
                        installations.Add(javaExe);
                    }
                }
            }
        }

        return installations;
    }
}

/// <summary>
/// Java 版本信息
/// </summary>
public class JavaVersionInfo
{
    /// <summary>
    /// 完整版本字符串
    /// </summary>
    public required string VersionString { get; set; }

    /// <summary>
    /// 主版本号（如 8, 11, 17, 21）
    /// </summary>
    public required int MajorVersion { get; set; }

    /// <summary>
    /// 是否为 LTS 版本
    /// </summary>
    public required bool IsLTS { get; set; }

    /// <summary>
    /// 供应商（如 Oracle, OpenJDK, Microsoft）
    /// </summary>
    public required string Vendor { get; set; }

    /// <summary>
    /// 完整的版本输出信息
    /// </summary>
    public required string FullOutput { get; set; }

    public override string ToString()
    {
        return $"Java {MajorVersion} ({Vendor}) {(IsLTS ? "LTS" : "")}";
    }
}