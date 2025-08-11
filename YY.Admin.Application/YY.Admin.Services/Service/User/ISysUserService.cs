using YY.Admin.Services.Service.User;

namespace YY.Admin.Services.Service.User
{
    public interface ISysUserService
    {
        Task<List<SysUser>> GetUsersAsync();
        Task<SqlSugarPagedList<UserOutput>> PageAsync(PageUserInput input);
    }
}
