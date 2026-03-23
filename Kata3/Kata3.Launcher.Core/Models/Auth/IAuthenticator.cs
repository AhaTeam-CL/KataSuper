namespace Kata3.Launcher.Core.Models.Auth;

public interface IAuthenticator
{
    Task<RootAccount> AuthenticateAsync();
}