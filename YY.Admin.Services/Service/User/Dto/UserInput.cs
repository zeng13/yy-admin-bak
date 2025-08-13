using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YY.Admin.Services.Service
{
    /// <summary>
    /// 获取用户分页列表输入参数
    /// </summary>
    public class PageUserInput : PagedRequestBase
    {
        /// <summary>
        /// 租户Id
        /// </summary>
        public long TenantId { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 职位名称
        /// </summary>
        public string PosName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 查询时所选机构Id
        /// </summary>
        public long OrgId { get; set; }
    }
}
