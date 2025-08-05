using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YY.Admin.Application.Service
{
    public interface ISysMenuService
    {
        Task<List<MenuOutput>> GetLoginMenuTree();
    }
}
