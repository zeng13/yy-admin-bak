using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YY.Admin.Core.SqlSugar
{
    public interface ISqlSugarDbContext
    {
        SqlSugarClient Db { get; }
    }
}
