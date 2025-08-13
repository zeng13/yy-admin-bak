 

namespace YY.Admin.Core;

/// <summary>
/// 系统租户配置参数表
/// </summary>
[SugarTable("sys_tenant_config", "系统租户配置参数表")]
[SysTable]
public partial class SysTenantConfig : SysConfig
{
    /// <summary>
    /// 无效字段，用于忽略实体类的Value字段
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    private new string? Value { get; set; }
}