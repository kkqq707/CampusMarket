using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Data;
using CampusMarket.Web.Models.Enums;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Controllers
{
    /// <summary>
    /// 用户控制器 — 用户公开主页
    /// </summary>
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserController> _logger;

        public UserController(ApplicationDbContext context, ILogger<UserController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ================================================================
        // GET: /User/Profile/{id}
        // 用户公开主页（允许未登录查看）
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Profile(int id)
        {
            // 查询用户基本信息
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["Error"] = "用户不存在。";
                return RedirectToAction("Index", "Home");
            }

            // 查询该用户收到的评价
            var reviews = await _context.Reviews
                .Include(r => r.Reviewer)
                .Include(r => r.Order)
                    .ThenInclude(o => o.Product)
                .Where(r => r.TargetUserId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            // 计算平均评分
            double avgRating = reviews.Count > 0
                ? Math.Round(reviews.Average(r => r.Rating), 1)
                : 0;

            // 映射评价列表
            var reviewItems = reviews.Select(r => new ReviewItemViewModel
            {
                Id = r.Id,
                ReviewerId = r.ReviewerId,
                ReviewerName = r.Reviewer.UserName,
                TargetUserId = r.TargetUserId,
                TargetUserName = user.UserName,
                Rating = r.Rating,
                Content = r.Content,
                CreatedAt = r.CreatedAt,
                ProductTitle = r.Order?.Product?.Title,
            }).ToList();

            // 查询该用户正在出售的商品
            var onSaleProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.SellerId == id && p.Status == ProductStatus.OnSale)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var model = new UserProfileViewModel
            {
                UserId = user.Id,
                StudentNo = user.StudentNo,
                UserName = user.UserName,
                RealName = user.RealName,
                AvatarUrl = user.AvatarUrl,
                CreatedAt = user.CreatedAt,
                IsBlocked = user.IsBlocked,
                AverageRating = avgRating,
                ReviewCount = reviews.Count,
                ReceivedReviews = reviewItems,
                OnSaleProducts = onSaleProducts,
            };

            return View(model);
        }
    }
}
