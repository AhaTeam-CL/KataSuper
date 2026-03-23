# Kata3 Minecraft Launcher

一个基于 .NET 10.0 的现代化 Minecraft 启动器，提供智能 Java 运行时检测、游戏错误分析和快速资源下载功能。

## 📋 目录

- [特性](#特性)
- [系统要求](#系统要求)
- [安装指南](#安装指南)
- [使用方法](#使用方法)
- [核心功能](#核心功能)
- [构建与开发](#构建与开发)
- [项目结构](#项目结构)
- [常见问题](#常见问题)

## ✨ 特性

### 核心功能
- 🚀 **快速启动** - 优化的资源下载和版本管理
- 🔍 **智能 Java 检测** - 自动识别 Java 版本并验证兼容性
- 🛠️ **错误分析** - 日志解析与智能诊断
- 📦 **版本管理** - 支持多版本共存和自动补全
- 🎮 **离线/在线模式** - 支持本地账户和 Microsoft 账户认证

### 技术亮点
- ✅ **.NET 10.0** - 基于最新 .NET 框架
- ✅ **异步处理** - 全异步启动流程，响应迅速
- ✅ **并发下载** - 多线程资源下载，效率提升
- ✅ **跨平台** - 支持 Windows 及其他 .NET 支持的平台

## 💻 系统要求

### 最低要求
- **操作系统**: Windows 10/11 (版本 24H2 或更高)
- **.NET 运行时**: .NET 10.0 SDK 或更高版本
- **内存**: 至少 2GB 可用内存
- **磁盘空间**: 至少 500MB 可用空间（不含游戏文件）

### 推荐配置
- **Java 版本**: 
  - Minecraft 1.16.x 及以下：Java 8
  - Minecraft 1.17.x：Java 16
  - Minecraft 1.18.x - 1.20.x：Java 17
  - Minecraft 1.21.x+：Java 21
- **内存**: 4GB 以上（根据游戏版本调整）

## 📥 安装指南

### 方法一：从源码构建

1. **克隆仓库**
   ```bash
   git clone <repository-url>
   cd KataCore
   ```

2. **安装 .NET SDK**
   - 下载地址：https://dotnet.microsoft.com/download/dotnet/10.0
   - 确保安装 .NET 10.0 SDK 或更高版本

3. **还原依赖**
   ```bash
   dotnet restore
   ```

4. **构建项目**
   ```bash
   dotnet build --configuration Release
   ```

5. **发布应用**（可选）
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained
   ```

### 方法二：直接使用编译版本

1. 下载发布的 `.dll` 文件或可执行文件
2. 确保系统已安装 .NET 10.0 运行时
3. 运行程序或集成到您的项目中

## 🎯 使用方法

### 基本启动示例

```csharp
using Kata3.Launcher.Core;
using Kata3.Launcher.Core.Models.Launch;

// 创建启动器实例
var launcher = new MinecraftLauncher();

// 配置启动选项
var options = new LaunchOptions
{
    VersionName = "1.20.4",
    MinecraftRoot = @"C:\Users\YourName\AppData\Roaming\.minecraft",
    WorkingDirectory = @"C:\Users\YourName\AppData\Roaming\.minecraft",
    JavaPath = "java", // 或使用完整路径，如 @"C:\Program Files\Java\jdk-17\bin\java.exe"
    MaxMemory = 4096,  // MB
    MinMemory = 1024,  // MB
    Account = new RootAccount
    {
        Username = "PlayerName",
        Uuid = "your-uuid-here",
        AccessToken = "your-access-token-here"
    }
};

// 启动游戏
var result = await launcher.LaunchAsync(options);

if (!result.Success)
{
    Console.WriteLine($"启动失败：{result.Error}");
}
```

### Microsoft 账户认证

```csharp
// 初始化认证（需要实现 OAuth2 流程）
var account = await launcher.AuthenticateWithMicrosoftAsync(redirectUrl);

// 使用认证后的账户启动
options.Account = account;
var result = await launcher.LaunchAsync(options);
```

### 仅检查游戏完整性

```csharp
// 不启动游戏，只检查和补全缺失的文件
await launcher.EnsureGameIntegrityAsync(minecraftRoot, versionId);
```

## 🔧 核心功能详解

### 1. Java 运行时检测

启动器会自动检测 Java 环境并提供详细的兼容性检查：

#### 检测流程
1. **查找 Java 安装**
   - 检查环境变量 `PATH` 中的 `java` 命令
   - 扫描常见安装目录（Program Files、LocalAppData 等）
   - 支持自定义 Java 路径

2. **版本识别**
   - 执行 `java -version` 获取版本信息
   - 解析版本号、供应商（Oracle/OpenJDK/Microsoft 等）
   - 识别 LTS 版本

3. **兼容性验证**
   ```
   Minecraft 版本 → Java 版本映射：
   ├─ 1.8 - 1.16.x  → Java 8
   ├─ 1.17.x        → Java 16+
   ├─ 1.18 - 1.20.x → Java 17+
   └─ 1.21.x+       → Java 21+
   ```

#### 错误提示示例

如果 Java 版本不兼容，您会看到：
```
Java 版本不兼容！当前版本：Java 8，需要：Java 17+

[智能分析] 检测到 Java 版本不匹配问题。
建议：安装并使用正确的 Java 版本。Minecraft 1.18-1.20 需要 Java 17，1.21+ 需要 Java 21。
```

### 2. 游戏错误分析

启动失败时，自动分析日志文件并提供诊断建议：

#### 支持的错误类型

| 错误类型 | 检测模式 | 解决方案 |
|---------|---------|---------|
| **Java 版本不兼容** | `UnsupportedClassVersionError` | 安装正确的 Java 版本 |
| **内存不足** | `OutOfMemoryError` | 增加最大内存分配 |
| **认证失败** | `AuthenticationException` | 重新登录或检查网络 |
| **图形驱动问题** | `OpenGL` 相关错误 | 更新显卡驱动 |
| **模组加载失败** | `ModLoadingError` | 检查模组兼容性 |
| **资源缺失** | `FileNotFoundException` | 重新下载游戏文件 |

#### 工作原理

```csharp
// 启动失败后自动分析日志
if (!result.Success && logPathResolver.HasLogs(minecraftRoot))
{
    var logContent = await File.ReadAllTextAsync(logPath);
    var analysisResults = errorAnalyzer.Analyze(logContent);
    
    if (analysisResults.Any())
    {
        result.Error += $"\n\n[智能分析] {analysisResults.First().Description}\n建议：{analysisResults.First().Solution}";
    }
}
```

#### 示例输出

```
启动失败：游戏进程异常退出。

[智能分析] 检测到内存不足问题。当前分配的内存不足以运行此版本的 Minecraft。
建议：在启动器设置中增加最大内存分配，建议至少 4GB（4096MB）以上。
```

## 🛠️ 构建与开发

### 开发环境配置

1. **IDE 推荐**
   - JetBrains Rider 2023.x 或更高版本
   - Visual Studio 2022 (v17.8+)
   - VS Code + C# Dev Kit 扩展

2. **安装 .NET SDK**
   ```bash
   # 验证 SDK 版本
   dotnet --version
   # 应显示：10.0.103 或更高
   ```

### 常用命令

```bash
# 还原 NuGet 包
dotnet restore

# 调试构建
dotnet build

# 发布构建（Release 模式）
dotnet build --configuration Release

# 运行测试
dotnet test

# 清理构建产物
dotnet clean

# 发布为独立应用
dotnet publish -c Release -r win-x64 --self-contained true
```

### 项目结构

```
KataCore/
├── Kata3/                          # 主项目
│   ├── Kata3.Launcher.Core/       # 启动器核心库
│   │   ├── Models/                # 数据模型
│   │   │   ├── Auth/              # 认证相关模型
│   │   │   ├── Launch/            # 启动选项和结果
│   │   │   └── Minecraft/         # Minecraft 数据结构
│   │   ├── Services/              # 核心服务
│   │   │   ├── Asset/             # 资源下载管理
│   │   │   ├── Auth/              # 认证服务
│   │   │   ├── Error/             # 错误分析服务 ⭐
│   │   │   ├── Launch/            # 启动流程控制
│   │   │   ├── Library/           # 库文件解析
│   │   │   └── Version/           # 版本管理
│   │   ├── Tools/                 # 工具类
│   │   │   ├── Java.cs            # Java 运行时检测 ⭐
│   │   │   ├── Minecraft.cs       # Minecraft 工具
│   │   │   └── MinecraftDownloader.cs
│   │   └── Utilities/             # 辅助工具
│   ├── MinecraftLauncher.cs       # 启动器主入口
│   └── Kata3.csproj
├── DownLoaderTest/                # 下载测试项目
├── Kata3Test/                     # 主程序测试入口
└── Kata3.sln                      # 解决方案文件
```

### 代码规范

- **命名约定**: 使用 PascalCase 表示类和方法，camelCase 表示局部变量
- **异步编程**: 所有 I/O 操作使用 `async/await`
- **空值处理**: 启用 nullable reference types，使用 `?` 标注可空类型
- **注释**: 公共 API 必须使用 XML 文档注释

## ❓ 常见问题

### Q1: 启动时报"无法检测 Java 运行时环境"
**解决方案**:
1. 确认已安装 Java（推荐 Java 17 或 Java 21 LTS 版本）
2. 将 Java 添加到系统环境变量 `PATH`
3. 或在启动选项中指定 Java 完整路径：
   ```csharp
   JavaPath = @"C:\Program Files\Java\jdk-17\bin\java.exe"
   ```

### Q2: 游戏崩溃，如何查看错误分析？
**解答**: 
启动器会自动分析日志文件并在错误信息中显示 `[智能分析]` 提示。如果没有自动分析，请检查：
- 日志目录是否存在：`%APPDATA%\.minecraft\logs\latest.log`
- 是否有读取权限

### Q3: 如何增加内存分配？
**解答**:
在 `LaunchOptions` 中设置：
```csharp
MaxMemory = 8192,  // 最大 8GB
MinMemory = 2048,  // 最小 2GB
```

### Q4: 支持哪些 Minecraft 版本？
**解答**:
理论上支持所有主流版本（1.0 - 最新版本），但需要正确配置对应的 Java 版本。

### Q5: 可以用于商业目的吗？
**解答**:
本项目仅供学习和个人使用。如需商业用途，请确保遵守 Mojang EULA 和相关开源许可证。

## 📄 许可证

本项目采用 MIT 许可证（具体请参考 LICENSE 文件）

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

## 📧 联系方式

如有问题或建议，请通过以下方式联系：
- 提交 GitHub Issue
- 发送邮件至项目维护者

---

**注意**: 本项目与 Mojang Studios 无关，Minecraft 是 Mojang Synergies AB 的商标。
