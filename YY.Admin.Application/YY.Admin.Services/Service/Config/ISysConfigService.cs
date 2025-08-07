using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YY.Admin.Services.Service.Config
{
    public interface ISysConfigService
    {
        Task<T> GetConfigValue<T>(string code);
    }
}
