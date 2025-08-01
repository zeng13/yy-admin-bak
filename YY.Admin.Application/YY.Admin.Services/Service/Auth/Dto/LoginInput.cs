

namespace YY.Admin.Application.Service
{
    public class LoginInput
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public long TenantId { get; set; }
        public bool RememberMe { get; set; }
    }
}
