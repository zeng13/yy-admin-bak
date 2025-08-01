

namespace YY.Admin.Application.Service
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public SysUser? User { get; set; }
        public string Token { get; set; } = string.Empty;
    }
}
