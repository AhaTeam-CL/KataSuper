using System.Net.Http;
using System.Text.Json;
using System.Web;
using Kata3.Launcher.Core.Models.Auth;

namespace Kata3.Launcher.Core.Services.Auth;

public class MicrosoftAuthenticator : IAuthenticator
{
    private readonly HttpClient _httpClient;
    private const string ClientId = "76a58420-e8e3-4b1e-abaa-bd9efcfd39cb";
    private const string RedirectUri = "https://login.live.com/oauth20_desktop.srf";
    private const string AuthUrl = "https://login.live.com/oauth20_authorize.srf";
    private const string TokenUrl = "https://login.live.com/oauth20_token.srf";

    public MicrosoftAuthenticator(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<RootAccount> AuthenticateAsync()
    {
        // 1. 获取授权码
        var authCode = await GetAuthorizationCode();
        if (string.IsNullOrEmpty(authCode))
            throw new InvalidOperationException("无法获取授权码");

        // 2. 交换访问令牌
        var accessToken = await ExchangeAccessToken(authCode);
        if (string.IsNullOrEmpty(accessToken))
            throw new InvalidOperationException("无法获取访问令牌");

        // 3. 获取用户信息
        var profile = await GetUserProfile(accessToken);
        if (profile == null)
            throw new InvalidOperationException("无法获取用户资料");

        return new RootAccount
        {
            UserName = profile.Name,
            Uuid = Guid.Parse(profile.Uuid),
            AccessToken = accessToken,
            ClientId = ClientId,
            Xuid = profile.Xuid,
            UserType = "msa"
        };
    }

    public async Task<RootAccount> HandleRedirectUrlAsync(string redirectUrl)
    {
        // 从重定向URL中提取授权码
        var uri = new Uri(redirectUrl);
        var queryParameters = System.Web.HttpUtility.ParseQueryString(uri.Query);
        var authCode = queryParameters["code"];

        if (string.IsNullOrEmpty(authCode))
            throw new InvalidOperationException("无法从重定向URL中提取授权码");

        // 2. 交换访问令牌
        var accessToken = await ExchangeAccessToken(authCode);
        if (string.IsNullOrEmpty(accessToken))
            throw new InvalidOperationException("无法获取访问令牌");

        // 3. 获取用户信息
        var profile = await GetUserProfile(accessToken);
        if (profile == null)
            throw new InvalidOperationException("无法获取用户资料");

        return new RootAccount
        {
            UserName = profile.Name,
            Uuid = Guid.Parse(profile.Uuid),
            AccessToken = accessToken,
            ClientId = ClientId,
            Xuid = profile.Xuid,
            UserType = "msa"
        };
    }

    // 保留原始方法用于控制台环境
    private async Task<string?> GetAuthorizationCode()
    {
        // 在实际实现中，这里需要打开浏览器让用户登录并授权
        // 由于环境限制，这里返回一个占位符
        Console.WriteLine("请在浏览器中完成 Microsoft 账户登录和授权。");
        Console.WriteLine("授权完成后，请将重定向URL中的code参数值粘贴到这里：");
        return Console.ReadLine();
    }

    private async Task<string?> ExchangeAccessToken(string authCode)
    {
        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            {"client_id", ClientId},
            {"code", authCode},
            {"grant_type", "authorization_code"},
            {"redirect_uri", RedirectUri}
        });

        var response = await _httpClient.PostAsync(TokenUrl, content);
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        return doc.RootElement.TryGetProperty("access_token", out var token) ? token.GetString() : null;
    }

    private async Task<ProfileResponse?> GetUserProfile(string accessToken)
    {
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        
        var response = await _httpClient.GetAsync("https://api.minecraftservices.com/minecraft/profile");
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        
        if (doc.RootElement.TryGetProperty("id", out var id) && 
            doc.RootElement.TryGetProperty("name", out var name))
        {
            return new ProfileResponse
            {
                Uuid = id.GetString()!,
                Name = name.GetString()!,
                Xuid = doc.RootElement.TryGetProperty("xuid", out var xuid) ? xuid.GetString() ?? "" : ""
            };
        }
        
        return null;
    }
}

class ProfileResponse
{
    public required string Uuid { get; set; }
    public required string Name { get; set; }
    public string Xuid { get; set; } = "";
}