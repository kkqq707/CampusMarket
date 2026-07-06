using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Data;
using CampusMarket.Web.Models;
using CampusMarket.Web.Models.Enums;
using CampusMarket.Web.Services;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Controllers
{
    /// <summary>
    /// 投诉控制器 — 我的投诉、创建投诉、投诉详情
    /// </summary>
    [Authorize]
    public class ComplaintController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<ComplaintController> _logger;

        public ComplaintController(
            ApplicationDbContext context,
            IFileUploadService fileUploadService,
            ILogger<ComplaintController> logger)
        {
            _context = context;
            _fileUploadService = fileUploadService;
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

        /// <summary>
        /// 当前用户是否为管理员
        /// </summary>
        private bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }

        // ================================================================
        // GET: /Complaint  /Complaint/Index
        // 我的投诉列表
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUserId = GetCurrentUserId();

            var complaints = await _context.Complaints
                .Include(c => c.TargetUser)
                .Include(c => c.Product)
                .Include(c => c.Order)
                .Where(c => c.ComplainantId == currentUserId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var model = new ComplaintIndexViewModel
            {
                Complaints = complaints.Select(c => new ComplaintListItemViewModel
                {
                    Id = c.Id,
                    TargetUserName = c.TargetUser?.UserName ?? "未知用户",
                    ReasonSummary = c.Reason.Length > 50
                        ? c.Reason[..50] + "..."
                        : c.Reason,
                    Status = c.Status,
                    CreatedAt = c.CreatedAt,
                    ProductTitle = c.Product?.Title,
                    OrderId = c.OrderId,
                }).ToList(),
            };

            return View(model);
        }

        // ================================================================
        // GET: /Complaint/Details/{id}
        // 投诉详情
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var currentUserId = GetCurrentUserId();
            var isAdmin = IsAdmin();

            var complaint = await _context.Complaints
                .Include(c => c.Complainant)
                .Include(c => c.TargetUser)
                .Include(c => c.Product)
                .Include(c => c.Order)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (complaint == null)
            {
                return NotFound();
            }

            // 权限检查：只有投诉人本人或管理员可以查看
            if (complaint.ComplainantId != currentUserId && !isAdmin)
            {
                _logger.LogWarning("用户 {UserId} 尝试查看无权访问的投诉 {ComplaintId}", currentUserId, id);
                TempData["Error"] = "您无权查看该投诉。";
                return RedirectToAction("Index");
            }

            var model = new ComplaintDetailViewModel
            {
                Id = complaint.Id,
                ComplainantId = complaint.ComplainantId,
                ComplainantName = complaint.Complainant?.UserName ?? "未知用户",
                TargetUserId = complaint.TargetUserId,
                TargetUserName = complaint.TargetUser?.UserName ?? "未知用户",
                ProductId = complaint.ProductId,
                ProductTitle = complaint.Product?.Title,
                OrderId = complaint.OrderId,
                Reason = complaint.Reason,
                EvidenceUrl = complaint.EvidenceUrl,
                Status = complaint.Status,
                AdminReply = complaint.AdminReply,
                CreatedAt = complaint.CreatedAt,
                HandledAt = complaint.HandledAt,
            };

            return View(model);
        }

        // ================================================================
        // GET: /Complaint/Create?productId=1&orderId=1&targetUserId=1
        // 创建投诉页面
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Create(int? productId, int? orderId, int? targetUserId)
        {
            var currentUserId = GetCurrentUserId();

            // 检查是否被封禁
            if (await IsCurrentUserBlockedAsync())
            {
                TempData["Error"] = "您的账号已被封禁，无法提交投诉。";
                return RedirectToAction("Index", "Home");
            }

            // 必须至少提供一个投诉对象参数
            if (!productId.HasValue && !orderId.HasValue && !targetUserId.HasValue)
            {
                TempData["Error"] = "请选择投诉对象。";
                return RedirectToAction("Index", "Home");
            }

            var model = new ComplaintCreateViewModel();

            // 场景 C：投诉用户（targetUserId 有值）
            if (targetUserId.HasValue)
            {
                var targetUser = await _context.Users.FindAsync(targetUserId.Value);
                if (targetUser == null)
                {
                    TempData["Error"] = "被投诉用户不存在。";
                    return RedirectToAction("Index", "Home");
                }

                if (targetUser.Id == currentUserId)
                {
                    TempData["Error"] = "不能投诉自己。";
                    return RedirectToAction("Index", "Home");
                }

                model.TargetUserId = targetUser.Id;
                model.TargetUserName = targetUser.UserName;
            }

            // 场景 B：投诉订单（orderId 有值，优先级高于 productId）
            if (orderId.HasValue)
            {
                var order = await _context.Orders
                    .Include(o => o.Product)
                    .Include(o => o.Buyer)
                    .Include(o => o.Seller)
                    .FirstOrDefaultAsync(o => o.Id == orderId.Value);

                if (order == null)
                {
                    TempData["Error"] = "订单不存在。";
                    return RedirectToAction("Index");
                }

                // 当前用户必须是订单买家或卖家
                var isBuyer = order.BuyerId == currentUserId;
                var isSeller = order.SellerId == currentUserId;

                if (!isBuyer && !isSeller)
                {
                    TempData["Error"] = "您无权投诉该订单。";
                    return RedirectToAction("Index");
                }

                // 确定被投诉人：投诉交易对方
                var orderTargetUserId = isBuyer ? order.SellerId : order.BuyerId;

                if (orderTargetUserId == currentUserId)
                {
                    TempData["Error"] = "不能投诉自己。";
                    return RedirectToAction("Index");
                }

                model.TargetUserId = orderTargetUserId;
                model.TargetUserName = isBuyer ? order.Seller.UserName : order.Buyer.UserName;
                model.OrderId = order.Id;
                model.ProductId = order.ProductId;
                model.ProductTitle = order.Product.Title;
            }
            // ================================================================
            // 场景 A：投诉商品（productId 有值）
            // ================================================================
            else if (productId.HasValue)
            {
                var product = await _context.Products
                    .Include(p => p.Seller)
                    .FirstOrDefaultAsync(p => p.Id == productId.Value);

                if (product == null)
                {
                    TempData["Error"] = "商品不存在。";
                    return RedirectToAction("Index");
                }

                if (product.SellerId == currentUserId)
                {
                    TempData["Error"] = "不能投诉自己的商品。";
                    return RedirectToAction("Index");
                }

                model.TargetUserId = product.SellerId;
                model.TargetUserName = product.Seller.UserName;
                model.ProductId = product.Id;
                model.ProductTitle = product.Title;
            }

            // 最终安全检查：用户不能投诉自己
            if (model.TargetUserId == currentUserId)
            {
                TempData["Error"] = "不能投诉自己。";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // ================================================================
        // POST: /Complaint/Create
        // 提交投诉
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ComplaintCreateViewModel model)
        {
            var currentUserId = GetCurrentUserId();

            // 检查是否被封禁
            if (await IsCurrentUserBlockedAsync())
            {
                TempData["Error"] = "您的账号已被封禁，无法提交投诉。";
                return RedirectToAction("Index", "Home");
            }

            // 基本验证
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 重新校验投诉对象（不信任前端传来的 TargetUserId）
            int finalTargetUserId;
            string finalTargetUserName;

            // 场景 B：投诉订单
            if (model.OrderId.HasValue)
            {
                var order = await _context.Orders
                    .Include(o => o.Product)
                    .Include(o => o.Buyer)
                    .Include(o => o.Seller)
                    .FirstOrDefaultAsync(o => o.Id == model.OrderId.Value);

                if (order == null)
                {
                    TempData["Error"] = "订单不存在。";
                    return RedirectToAction("Index");
                }

                var isBuyer = order.BuyerId == currentUserId;
                var isSeller = order.SellerId == currentUserId;

                if (!isBuyer && !isSeller)
                {
                    TempData["Error"] = "您无权投诉该订单。";
                    return RedirectToAction("Index");
                }

                finalTargetUserId = isBuyer ? order.SellerId : order.BuyerId;
                finalTargetUserName = isBuyer ? order.Seller.UserName : order.Buyer.UserName;

                // 使用订单关联的商品信息
                model.ProductId = order.ProductId;
                model.ProductTitle = order.Product.Title;
            }

            // 场景 A：投诉商品
            else if (model.ProductId.HasValue)
            {
                var product = await _context.Products
                    .Include(p => p.Seller)
                    .FirstOrDefaultAsync(p => p.Id == model.ProductId.Value);

                if (product == null)
                {
                    TempData["Error"] = "商品不存在。";
                    return RedirectToAction("Index");
                }

                finalTargetUserId = product.SellerId;
                finalTargetUserName = product.Seller.UserName;
                model.ProductTitle = product.Title;
            }

            // 场景 C：投诉用户
            else
            {
                var targetUser = await _context.Users.FindAsync(model.TargetUserId);
                if (targetUser == null)
                {
                    ModelState.AddModelError("TargetUserId", "被投诉用户不存在。");
                    return View(model);
                }

                finalTargetUserId = targetUser.Id;
                finalTargetUserName = targetUser.UserName;
            }

            // 用户不能投诉自己
            if (finalTargetUserId == currentUserId)
            {
                TempData["Error"] = "不能投诉自己。";
                return RedirectToAction("Index");
            }

            // Reason 验证：10-1000 字
            var reason = model.Reason?.Trim() ?? string.Empty;
            if (reason.Length < 10 || reason.Length > 1000)
            {
                ModelState.AddModelError("Reason", "投诉理由长度为10-1000个字符。");
                return View(model);
            }

            // 上传证据图片
            string? evidenceUrl = null;
            try
            {
                evidenceUrl = await _fileUploadService.UploadImageAsync(model.EvidenceFile, "complaints");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("EvidenceFile", ex.Message);
                return View(model);
            }

            // 创建投诉
            var complaint = new Complaint
            {
                ComplainantId = currentUserId,
                TargetUserId = finalTargetUserId,
                ProductId = model.ProductId,
                OrderId = model.OrderId,
                Reason = reason,
                EvidenceUrl = evidenceUrl,
                Status = ComplaintStatus.Pending,
                CreatedAt = DateTime.Now,
            };

            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {ComplainantId} 提交了投诉 {ComplaintId}，被投诉人 {TargetUserId}，商品 {ProductId}，订单 {OrderId}",
                currentUserId, complaint.Id, finalTargetUserId, model.ProductId, model.OrderId);

            TempData["Success"] = "投诉已提交，等待管理员处理。";
            return RedirectToAction("Details", new { id = complaint.Id });
        }
    }
}
