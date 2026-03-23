using System.Text.Json;
using Kata3.Launcher.Core.Exceptions;

namespace Kata3.Launcher.Core.Utilities;

/// <summary>
/// JSON 操作辅助类
/// </summary>
public static class JsonHelper
{
    private static readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip };

    /// <summary>
    /// 反序列化 JSON 字符串
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="json">JSON 字符串</param>
    /// <returns>反序列化后的对象</returns>
    /// <exception cref="ArgumentException">当输入为空时抛出</exception>
    public static T Deserialize<T>(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new ArgumentException("JSON 字符串不能为空", nameof(json));
        
        try
        {
            return JsonSerializer.Deserialize<T>(json, _options) ?? throw new InvalidOperationException("反序列化结果为 null");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"JSON 反序列化失败：{ex.Message}", ex);
        }
    }

    /// <summary>
    /// 序列化对象为 JSON 字符串
    /// </summary>
    /// <typeparam name="T">源类型</typeparam>
    /// <param name="obj">要序列化的对象</param>
    /// <returns>JSON 字符串</returns>
    /// <exception cref="ArgumentException">当对象为 null 时抛出</exception>
    public static string Serialize<T>(T obj)
    {
        if (obj == null)
            throw new ArgumentNullException(nameof(obj), "无法序列化空对象");
        
        try
        {
            return JsonSerializer.Serialize(obj, _options);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"JSON 序列化失败：{ex.Message}", ex);
        }
    }
}