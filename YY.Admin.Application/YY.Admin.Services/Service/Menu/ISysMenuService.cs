using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YY.Admin.Services.Service.Menu
{
    public interface ISysMenuService
    {
        Task<List<MenuOutput>> GetLoginMenuTree();
    }
}
