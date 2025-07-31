

using System.Collections;
using System.Reflection;
using YY.Admin.Core.Option;

namespace YY.Admin.Core.SeedData;

/// <summary>
/// 系统租户菜单表种子数据
/// </summary>
[IgnoreUpdateSeed]
public class SysTenantMenuSeedData : ISqlSugarEntitySeedData<SysTenantMenu>
{
    /// <summary>
    /// 种子数据
    /// </summary>
    /// <returns></returns>
    public IEnumerable<SysTenantMenu> HasData()
    {
        return new List<SysTenantMenu>();
    }

}