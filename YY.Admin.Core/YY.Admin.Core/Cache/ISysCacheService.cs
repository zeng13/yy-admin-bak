using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YY.Admin.Core
{
    public interface ISysCacheService
    {
        IDisposable? BeginCacheLock(string key, int msTimeout = 500, int msExpire = 10000, bool throwOnFailure = true);
        List<string> GetKeyList();
        bool Set(string key, object value);
        bool Set(string key, object value, TimeSpan expire);
        Task<TR> AdGetAsync<TR>(string cacheName, Func<Task<TR>> del, TimeSpan? expiry = default) where TR : class;
        // 其他方法声明...
    }
}
