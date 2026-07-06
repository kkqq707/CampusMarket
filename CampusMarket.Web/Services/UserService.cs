using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Data;
using CampusMarket.Web.Models;
using CampusMarket.Web.Models.Enums;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Services
{
    /// <summary>
    /// 用户服务实现
    /// </summary>
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        /// <inheritdoc />
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        /// <inheritdoc />
        public async Task<User?> GetByStudentNoAsync(string studentNo)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.StudentNo == studentNo);
        }

        /// <inheritdoc />
        public async Task<User?> GetByUserNameAsync(string userName)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == userName);
        }

        /// <inheritdoc />
        public async Task<bool> StudentNoExistsAsync(string studentNo)
        {
            return await _context.Users
                .AnyAsync(u => u.StudentNo == studentNo);
        }

        /// <inheritdoc />
        public async Task<User> RegisterAsync(RegisterViewModel model)
        {
            // 检查学号是否已存在
            if (await StudentNoExistsAsync(model.StudentNo))
            {
                throw new InvalidOperationException($"学号 {model.StudentNo} 已被注册。");
            }

            var user = new User
            {
                StudentNo = model.StudentNo,
                UserName = model.UserName,
                RealName = model.RealName,
                Phone = model.Phone,
                Role = UserRole.User,
                IsBlocked = false,
                CreatedAt = DateTime.Now,
            };

            // 哈希密码
            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        /// <inheritdoc />
        public async Task<User?> ValidateLoginAsync(string account, string password)
        {
            // 支持学号或用户名登录
            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.StudentNo == account || u.UserName == account);

            if (user == null)
            {
                return null;
            }

            // 检查是否被封禁
            if (user.IsBlocked)
            {
                return null;
            }

            // 验证密码
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return user;
        }

        /// <inheritdoc />
        public async Task<bool> IsBlockedAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user?.IsBlocked ?? false;
        }
    }
}
