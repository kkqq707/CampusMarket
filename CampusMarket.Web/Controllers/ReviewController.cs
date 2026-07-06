using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Data;
using CampusMarket.Web.Models;
using CampusMarket.Web.Models.Enums;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Controllers
{
    /// <summary>
    /// 评价控制器 — 创建评价
    /// </summary>
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReviewController> _logger;

        public ReviewController(ApplicationDbContext context, ILogger<ReviewController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// 获取当前登录用户ID
        /// </summary>
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim!);
        }

        /// <summary>
        /// 检查当前用户是否被封禁
        /// </summary>
        private async Task<bool> IsCurrentUserBlockedAsync()
        {
            var userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            return user?.IsBlocked ?? false;
        }

        // ================================================================
        // GET: /Review/Create?orderId=1
        // 创建评价页面
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Create(int orderId)
        {
            var currentUserId = GetCurrentUserId();

            // 查询订单
            var order = await _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Buyer)
                .Include(o => o.Seller)
                .Include(o => o.Reviews)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                TempData["Error"] = "订单不存在。";
                return RedirectToAction("Index", "Order");
            }

            // 只有买家或卖家可以评价该订单
            var isBuyer = order.BuyerId == currentUserId;
            var isSeller = order.SellerId == currentUserId;

            if (!isBuyer && !isSeller)
            {
                TempData["Error"] = "你无权评价该订单。";
                return RedirectToAction("Details", "Order", new { id = orderId });
            }

            // 订单状态必须是 Completed
            if (order.Status != OrderStatus.Completed)
            {
                TempData["Error"] = "订单完成后才能评价。";
                return RedirectToAction("Details", "Order", new { id = orderId });
            }

            // 检查是否已经评价过
            var hasReviewed = order.Reviews.Any(r => r.ReviewerId == currentUserId);
            if (hasReviewed)
            {
                TempData["Warning"] = "你已经评价过该订单。";
                return RedirectToAction("Details", "Order", new { id = orderId });
            }

            // 确定被评价人：买家评价卖家，卖家评价买家
            var targetUserId = isBuyer ? order.SellerId : order.BuyerId;
            var targetUserName = isBuyer ? order.Seller.UserName : order.Buyer.UserName;

            // 用户不能评价自己
            if (targetUserId == currentUserId)
            {
                TempData["Error"] = "不能评价自己。";
                return RedirectToAction("Details", "Order", new { id = orderId });
            }

            var model = new ReviewCreateViewModel
            {
                OrderId = order.Id,
                TargetUserId = targetUserId,
                TargetUserName = targetUserName,
                ProductTitle = order.Product.Title,
                Rating = 5,
            };

            return View(model);
        }

        // ================================================================
        // POST: /Review/Create
        // 提交评价
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewCreateViewModel model)
        {
            var currentUserId = GetCurrentUserId();

            // 检查是否被封禁
            if (await IsCurrentUserBlockedAsync())
            {
                TempData["Error"] = "您的账号已被封禁，无法提交评价。";
                return RedirectToAction("Index", "Order");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 查询订单
            var order = await _context.Orders
                .Include(o => o.Buyer)
                .Include(o => o.Seller)
                .Include(o => o.Reviews)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == model.OrderId);

            if (order == null)
            {
                TempData["Error"] = "订单不存在。";
                return RedirectToAction("Index", "Order");
            }

            // 订单状态必须是 Completed
            if (order.Status != OrderStatus.Completed)
            {
                TempData["Error"] = "订单完成后才能评价。";
                return RedirectToAction("Details", "Order", new { id = model.OrderId });
            }

            // 当前用户必须是买家或卖家
            var isBuyer = order.BuyerId == currentUserId;
            var isSeller = order.SellerId == currentUserId;

            if (!isBuyer && !isSeller)
            {
                TempData["Error"] = "你无权评价该订单。";
                return RedirectToAction("Details", "Order", new { id = model.OrderId });
            }

            // 服务端自动确定 TargetUserId，不信任前端传来的值
            var targetUserId = isBuyer ? order.SellerId : order.BuyerId;

            // 用户不能评价自己
            if (targetUserId == currentUserId)
            {
                TempData["Error"] = "不能评价自己。";
                return RedirectToAction("Details", "Order", new { id = model.OrderId });
            }

            // 检查是否已经评价过
            var hasReviewed = order.Reviews.Any(r => r.ReviewerId == currentUserId);
            if (hasReviewed)
            {
                TempData["Error"] = "你已经评价过该订单，不能重复评价。";
                return RedirectToAction("Details", "Order", new { id = model.OrderId });
            }

            // Rating 验证
            if (model.Rating < 1 || model.Rating > 5)
            {
                ModelState.AddModelError("Rating", "评分必须在1到5之间。");
                return View(model);
            }

            // Content 验证
            var content = model.Content?.Trim() ?? string.Empty;
            if (content.Length < 5 || content.Length > 500)
            {
                ModelState.AddModelError("Content", "评价内容长度为5-500个字符。");
                return View(model);
            }

            // 创建评价
            var review = new Review
            {
                OrderId = model.OrderId,
                ReviewerId = currentUserId,
                TargetUserId = targetUserId,
                Rating = model.Rating,
                Content = content,
                CreatedAt = DateTime.Now,
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {ReviewerId} 对订单 {OrderId} 用户 {TargetUserId} 提交了评价，评分 {Rating}",
                currentUserId, model.OrderId, targetUserId, model.Rating);

            TempData["Success"] = "评价提交成功！";
            return RedirectToAction("Details", "Order", new { id = model.OrderId });
        }
    }
}
