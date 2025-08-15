
namespace YY.Admin.Services.Service.Auth
{
    public interface ISysAuthService
    {
        Task<LoginOutput> LoginAsync(LoginInput request);
        Task LogoutAsync();
        Task<bool> IsAuthenticatedAsync();
        bool ValidateToken(string accessToken);
        SysUser? CurrentUser { get; }
        event EventHandler<SysUser?> UserChanged;
    }
}
