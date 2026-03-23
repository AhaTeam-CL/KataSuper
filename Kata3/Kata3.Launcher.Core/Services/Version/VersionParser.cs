using System.Text.Json;
using Kata3.Launcher.Core.Exceptions;
using Kata3.Launcher.Core.Models.Minecraft;

namespace Kata3.Launcher.Core.Services.Version;

/// <summary>
/// 版本配置文件解析器
/// </summary>
public class VersionParser
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    /// <summary>
    /// 异步解析版本配置文件
    /// </summary>
    /// <param name="jsonPath">配置文件路径</param>
    /// <returns>版本元数据</returns>
    /// <exception cref="VersionException">当文件不存在或解析失败时抛出</exception>
    public async Task<VersionMeta> ParseAsync(string jsonPath)
    {
        // 验证文件是否存在
        if (!File.Exists(jsonPath))
        {
            throw VersionException.JsonNotFound(Path.GetFileNameWithoutExtension(jsonPath));
        }

        try
        {
            await using var stream = File.OpenRead(jsonPath);
            var version = await JsonSerializer.DeserializeAsync<VersionMeta>(stream, JsonOptions);
            
            if (version == null)
            {
                throw VersionException.ParseFailed(jsonPath, new NullReferenceException("反序列化结果为 null"));
            }

            // 验证必要字段
            ValidateVersion(version, jsonPath);
            
            return version;
        }
        catch (JsonException ex)
        {
            throw VersionException.ParseFailed(jsonPath, ex);
        }
        catch (IOException ex)
        {
            throw VersionException.ParseFailed(jsonPath, ex);
        }
    }

    /// <summary>
    /// 验证版本元数据的完整性
    /// </summary>
    private static void ValidateVersion(VersionMeta version, string jsonPath)
    {
        var missingFields = new List<string>();

        if (string.IsNullOrWhiteSpace(version.Id))
            missingFields.Add("id");
        
        if (string.IsNullOrWhiteSpace(version.Type))
            missingFields.Add("type");
        
        if (version.MainClass == null)
            missingFields.Add("mainClass");

        if (missingFields.Count > 0)
        {
            throw VersionException.Incomplete(
                Path.GetFileNameWithoutExtension(jsonPath), 
                string.Join(", ", missingFields)
            );
        }
    }
}