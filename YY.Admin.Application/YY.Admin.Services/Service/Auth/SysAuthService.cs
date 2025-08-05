using System.Security.Cryptography;
using YY.Admin.Application.Service.Config;
using YY.Admin.Core.BusinessException;
using YY.Admin.Core.Session;
using YY.Admin.Core.Util;



namespace YY.Admin.Application.Service
{
    public class SysAuthService : ISysAuthService, ISingletonDependency
    {
        private SysUser? _currentUser;
        public SysUser? CurrentUser => _currentUser;
        public event EventHandler<SysUser?>? UserChanged;
        private readonly ISysCacheService _sysCacheService;
        private readonly ISqlSugarDbContext _dbContext;
        private readonly ISysConfigService _sysConfigService;
        private readonly IEventAggregator _eventAggregator;
        public SysAuthService(
            ISqlSugarDbContext dbContext,
            ISysCacheService sysCacheService,
            ISysConfigService sysConfigService,
            IEventAggregator eventAggregator) {
            _dbContext=dbContext;
            _sysCacheService=sysCacheService;
            _sysConfigService=sysConfigService;
            _eventAggregator = eventAggregator;
        }
        public async Task<LoginOutput> LoginAsync(LoginInput request)
        {
            try
            {
                // 判断密码错误次数（缓存30分钟）
                var keyPasswordErrorTimes = $"{CacheConst.KeyPasswordErrorTimes}{request.Username}";
                var passwordErrorTimes = _sysCacheService.Get<int>(keyPasswordErrorTimes);
                var passwordMaxErrorTimes = await _sysConfigService.GetConfigValue<int>(ConfigConst.SysPasswordMaxErrorTimes);
                if (passwordMaxErrorTimes < 1) passwordMaxErrorTimes = 10;
                if (passwordErrorTimes > passwordMaxErrorTimes) {
                 
                    return new LoginOutput
                    {
                        Success = false,
                        Message = "密码错误次数过多，账号已锁定，请半小时后重试！"
                    };
                }
                // 账号是否存在
                var user = await _dbContext.Db.Queryable<SysUser>().Includes(u => u.SysOrg).ClearFilter()
                    .WhereIF(request.TenantId > 0, u => (u.AccountType == AccountTypeEnum.SuperAdmin || u.TenantId == (request.TenantId)))
                    .WhereIF(!string.IsNullOrWhiteSpace(request.Username), u => u.Account.Equals(request.Username) || u.Phone.Equals(request.Username))
                    .FirstAsync();
                if (user == null)
                {
                    return new LoginOutput
                    {
                        Success = false,
                        Message = "用户名或者密码不正确"
                    };
                }
                // 账号是否被冻结
                if (user.Status == StatusEnum.Disable)
                {
                    return new LoginOutput
                    {
                        Success = false,
                        Message = "账号已冻结"
                    };
                };

                if (VerifyPassword(request.Password, keyPasswordErrorTimes, passwordErrorTimes, user))
                {
                    _currentUser = user;
                    AppSession.CurrentUser = user; // 更新静态会话
                    UserChanged?.Invoke(this, _currentUser);
                    return new LoginOutput
                    {
                        Success = true,
                        Message = "登录成功",
                        User = _currentUser,
                        Token =await GenerateToken(user)
                    };
                }
                else {
                    return new LoginOutput
                    {
                        Success = false,
                        Message = "用户名或者密码不正确！"
                    };
                }
            }
            catch (Exception ex)
            {
                return new LoginOutput
                {
                    Success = false,
                    Message = $"登录失败：{ex.Message}"
                };
            }
        }
        public bool VerifyPassword(string password, string keyPasswordErrorTimes, int passwordErrorTimes, SysUser user)
        {
            if (CryptogramUtil.CryptoType == CryptogramEnum.MD5.ToString())
            {
                if (user.Password.Equals(CryptogramUtil.Encrypt(password)))return true;
            }
            else
            {
                if (CryptogramUtil.Decrypt(user.Password).Equals(password)) return true;
            }
            _sysCacheService.Set(keyPasswordErrorTimes, ++passwordErrorTimes, TimeSpan.FromMinutes(30));
            return false;
        }
        public async Task LogoutAsync()
        {
         
            AppSession.CurrentUser = null; // 更新静态会话
            _currentUser = null;
            UserChanged?.Invoke(this, null);
            await Task.Delay(1000);
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            await Task.Delay(50);
            return _currentUser != null;
        }
        /// <summary>
        ///创建token
        /// </summary>
        /// <returns></returns>
        private async Task<string> GenerateToken(SysUser user)
        {
            user.LastLoginIp =await DeviceInfoUtil.GetPublicIpAddressAsync();
            //(user.LastLoginAddress, double? longitude, double? latitude) = CommonUtil.GetIpAddress(user.LastLoginIp);
            user.LastLoginTime = DateTime.Now;
            user.LastLoginDevice = DeviceInfoUtil.GetOsVersion();
            await _dbContext.Db.Updateable(user).UpdateColumns(u => new
            {
                u.LastLoginIp,
                //u.LastLoginAddress,
                u.LastLoginTime,
                u.LastLoginDevice,
            }).ExecuteCommandAsync();
            _eventAggregator.GetEvent<LoginUserEvent>().Publish(user);
            var bytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
