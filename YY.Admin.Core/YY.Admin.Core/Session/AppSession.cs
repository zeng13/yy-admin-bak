using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YY.Admin.Core.Session
{
    // 创建静态会话类
    public static class AppSession
    {
        private static readonly AsyncLocal<SysUser?> _currentUser = new AsyncLocal<SysUser?>();

        public static SysUser? CurrentUser
        {
            get => _currentUser.Value;
            set => _currentUser.Value = value;
        }
    }

}
