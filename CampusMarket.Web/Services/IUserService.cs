using CampusMarket.Web.Models;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Services
{
    /// <summary>
    /// 用户服务接口
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// 根据ID获取用户
        /// </summary>
        Task<User?> GetByIdAsync(int id);

        /// <summary>
        /// 根据学号获取用户
        /// </summary>
        Task<User?> GetByStudentNoAsync(string studentNo);

        /// <summary>
        /// 根据用户名获取用户
        /// </summary>
        Task<User?> GetByUserNameAsync(string userName);

        /// <summary>
        /// 检查学号是否已存在
        /// </summary>
        Task<bool> StudentNoExistsAsync(string studentNo);

        /// <summary>
        /// 注册新用户
        /// </summary>
        Task<User> RegisterAsync(RegisterViewModel model);

        /// <summary>
        /// 验证登录，返回 null 表示验证失败
        /// </summary>
        Task<User?> ValidateLoginAsync(string account, string password);

        /// <summary>
        /// 检查用户是否被封禁
        /// </summary>
        Task<bool> IsBlockedAsync(int userId);
    }
}
