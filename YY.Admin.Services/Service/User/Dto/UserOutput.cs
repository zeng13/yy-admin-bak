using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YY.Admin.Services.Service
{
    public class UserOutput 
    {
        /// <summary>
        /// 机构名称
        /// </summary>
        [BindDescription("机构名称", ShowScheme.普通文本, "Auto", 0)]
        public string OrgName { get; set; }

        /// <summary>
        /// 职位名称
        /// </summary>
        [BindDescription("职位名称", ShowScheme.普通文本, "Auto", 1)]
        public string PosName { get; set; }

        ///// <summary>
        ///// 角色名称
        ///// </summary>
        //public string RoleName { get; set; }

        ///// <summary>
        ///// 域用户
        ///// </summary>
        //public string DomainAccount { get; set; }
    }
}
