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
    /// 管理员后台控制器 — 仪表盘、用户管理、商品管理、订单管理、投诉处理、分类管理
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAiService _aiService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            ApplicationDbContext context,
            IAiService aiService,
            ILogger<AdminController> logger)
        {
            _context = context;
            _aiService = aiService;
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

        // 1. Index — 后台首页仪表盘
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Now.Date;

            var vm = new AdminDashboardViewModel
            {
                UserCount = await _context.Users.CountAsync(),
                ProductCount = await _context.Products.CountAsync(),
                OnSaleProductCount = await _context.Products.CountAsync(p => p.Status == ProductStatus.OnSale),
                SoldProductCount = await _context.Products.CountAsync(p => p.Status == ProductStatus.Sold),
                OrderCount = await _context.Orders.CountAsync(),
                CompletedOrderCount = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Completed),
                PendingComplaintCount = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.Pending),
                TodayNewProductCount = await _context.Products.CountAsync(p => p.CreatedAt >= today),
                AiAuditLogCount = await _context.AiAuditLogs.CountAsync(),
            };

            return View(vm);
        }

        // 2. Users — 用户管理
        [HttpGet]
        public async Task<IActionResult> Users(string? keyword)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(u =>
                    u.StudentNo.Contains(keyword) ||
                    u.UserName.Contains(keyword) ||
                    (u.RealName != null && u.RealName.Contains(keyword)));
            }

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new AdminUserListItemViewModel
                {
                    Id = u.Id,
                    StudentNo = u.StudentNo,
                    UserName = u.UserName,
                    RealName = u.RealName ?? "",
                    Phone = u.Phone ?? "",
                    Role = u.Role,
                    CreatedAt = u.CreatedAt,
                    IsBlocked = u.IsBlocked,
                    ProductCount = u.Products.Count,
                    ComplaintReceivedCount = u.ComplaintsReceived.Count,
                })
                .ToListAsync();

            var vm = new AdminUserIndexViewModel
            {
                Users = users,
                Keyword = keyword,
            };

            return View(vm);
        }

        // 3. BlockUser — 封禁用户
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockUser(int id)
        {
            var currentUserId = GetCurrentUserId();

            // 不能封禁自己
            if (id == currentUserId)
            {
                TempData["Error"] = "不能封禁自己。";
                return RedirectToAction(nameof(Users));
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["Error"] = "用户不存在。";
                return RedirectToAction(nameof(Users));
            }

            // 不能封禁其他管理员
            if (user.Role == UserRole.Admin)
            {
                TempData["Error"] = "不能封禁其他管理员。";
                return RedirectToAction(nameof(Users));
            }

            user.IsBlocked = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = "用户已封禁。";
            return RedirectToAction(nameof(Users));
        }

        // ================================================================
        // 4. UnblockUser — 解封用户
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnblockUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["Error"] = "用户不存在。";
                return RedirectToAction(nameof(Users));
            }

            user.IsBlocked = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = "用户已解封。";
            return RedirectToAction(nameof(Users));
        }

        // ================================================================
        // 5. Products — 商品管理
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Products(string? keyword, ProductStatus? status)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(p => p.Title.Contains(keyword));
            }

            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status.Value);
            }

            var products = await query
                .OrderByDescending(p => p.UpdatedAt)
                .Select(p => new AdminProductListItemViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    Status = p.Status,
                    CategoryName = p.Category.Name,
                    SellerName = p.Seller.UserName,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                })
                .ToListAsync();

            var vm = new AdminProductIndexViewModel
            {
                Products = products,
                Keyword = keyword,
                Status = status,
            };

            return View(vm);
        }

        // ================================================================
        // 6. ForceOffShelf — 强制下架商品
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForceOffShelf(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                TempData["Error"] = "商品不存在。";
                return RedirectToAction(nameof(Products));
            }

            if (product.Status == ProductStatus.Sold)
            {
                TempData["Error"] = "已售出的商品不能强制下架。";
                return RedirectToAction(nameof(Products));
            }

            product.Status = ProductStatus.OffShelf;
            product.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Success"] = "商品已强制下架。";
            return RedirectToAction(nameof(Products));
        }

        // ================================================================
        // 7. RestoreProduct — 恢复商品上架
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                TempData["Error"] = "商品不存在。";
                return RedirectToAction(nameof(Products));
            }

            if (product.Status == ProductStatus.Sold)
            {
                TempData["Error"] = "已售出的商品不能恢复上架。";
                return RedirectToAction(nameof(Products));
            }

            if (product.Status != ProductStatus.OffShelf)
            {
                TempData["Error"] = "只有已下架的商品可以恢复上架。";
                return RedirectToAction(nameof(Products));
            }

            product.Status = ProductStatus.OnSale;
            product.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Success"] = "商品已恢复上架。";
            return RedirectToAction(nameof(Products));
        }

        // ================================================================
        // 8. Orders — 订单管理
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Orders(OrderStatus? status)
        {
            var query = _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Buyer)
                .Include(o => o.Seller)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new AdminOrderListItemViewModel
                {
                    Id = o.Id,
                    ProductTitle = o.Product.Title,
                    Price = o.Price,
                    BuyerName = o.Buyer.UserName,
                    SellerName = o.Seller.UserName,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    CompletedAt = o.CompletedAt,
                })
                .ToListAsync();

            var vm = new AdminOrderIndexViewModel
            {
                Orders = orders,
                Status = status,
            };

            return View(vm);
        }

        // ================================================================
        // 9. CancelOrder — 管理员强制取消订单
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                TempData["Error"] = "订单不存在。";
                return RedirectToAction(nameof(Orders));
            }

            // 只有 Pending、Paid、Shipped 状态可以强制取消
            if (order.Status != OrderStatus.Pending &&
                order.Status != OrderStatus.Paid &&
                order.Status != OrderStatus.Shipped)
            {
                TempData["Error"] = "该订单状态不允许强制取消。";
                return RedirectToAction(nameof(Orders));
            }

            order.Status = OrderStatus.Cancelled;
            order.CancelledAt = DateTime.Now;

            // 如果商品不是 Sold，恢复为 OnSale
            if (order.Product.Status != ProductStatus.Sold)
            {
                order.Product.Status = ProductStatus.OnSale;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "订单已强制取消。";
            return RedirectToAction(nameof(Orders));
        }

        // ================================================================
        // 10. Complaints — 投诉管理
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Complaints(ComplaintStatus? status)
        {
            var query = _context.Complaints
                .Include(c => c.Complainant)
                .Include(c => c.TargetUser)
                .Include(c => c.Product)
                .Include(c => c.Order)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }

            var complaints = await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new AdminComplaintListItemViewModel
                {
                    Id = c.Id,
                    ComplainantName = c.Complainant.UserName,
                    TargetUserName = c.TargetUser.UserName,
                    ReasonSummary = c.Reason.Length > 50 ? c.Reason.Substring(0, 50) + "..." : c.Reason,
                    Status = c.Status,
                    CreatedAt = c.CreatedAt,
                    ProductTitle = c.Product != null ? c.Product.Title : null,
                    OrderId = c.OrderId,
                })
                .ToListAsync();

            var vm = new AdminComplaintIndexViewModel
            {
                Complaints = complaints,
                Status = status,
            };

            return View(vm);
        }

        // ================================================================
        // 11. ComplaintDetails — 投诉详情和处理
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> ComplaintDetails(int id)
        {
            var complaint = await _context.Complaints
                .Include(c => c.Complainant)
                .Include(c => c.TargetUser)
                .Include(c => c.Product)
                .Include(c => c.Order)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (complaint == null)
            {
                TempData["Error"] = "投诉不存在。";
                return RedirectToAction(nameof(Complaints));
            }

            var vm = new AdminComplaintDetailViewModel
            {
                Id = complaint.Id,
                ComplainantId = complaint.ComplainantId,
                ComplainantName = complaint.Complainant.UserName,
                TargetUserName = complaint.TargetUser.UserName,
                TargetUserId = complaint.TargetUserId,
                Reason = complaint.Reason,
                EvidenceUrl = complaint.EvidenceUrl,
                Status = complaint.Status,
                AdminReply = complaint.AdminReply,
                CreatedAt = complaint.CreatedAt,
                HandledAt = complaint.HandledAt,
                ProductTitle = complaint.Product?.Title,
                ProductId = complaint.ProductId,
                OrderId = complaint.OrderId,
                TargetUserIsBlocked = complaint.TargetUser.IsBlocked,
            };

            ViewBag.HandleModel = new AdminComplaintHandleViewModel
            {
                Id = complaint.Id,
                Status = complaint.Status,
                AdminReply = complaint.AdminReply,
            };

            // ========== AI 投诉辅助分析 ==========
            try
            {
                var adminUserId = GetCurrentUserId();
                var analysis = await _aiService.AnalyzeComplaintAsync(adminUserId, complaint.Id);
                ViewBag.AiComplaintAnalysis = analysis;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI 投诉分析失败，ComplaintId={ComplaintId}", complaint.Id);
                ViewBag.AiComplaintAnalysisError = "AI 分析暂时不可用。";
            }

            return View(vm);
        }

        // ================================================================
        // 12. HandleComplaint — 处理投诉
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HandleComplaint(AdminComplaintHandleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(ComplaintDetails), new { id = model.Id });
            }

            var complaint = await _context.Complaints.FindAsync(model.Id);
            if (complaint == null)
            {
                TempData["Error"] = "投诉不存在。";
                return RedirectToAction(nameof(Complaints));
            }

            complaint.Status = model.Status;
            complaint.AdminReply = model.AdminReply;

            // 如果状态变为 Resolved 或 Rejected，设置 HandledAt
            if (model.Status == ComplaintStatus.Resolved || model.Status == ComplaintStatus.Rejected)
            {
                complaint.HandledAt = DateTime.Now;
            }
            else
            {
                // Pending 或 Processing 状态，HandledAt 置空
                complaint.HandledAt = null;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "投诉处理结果已保存。";
            return RedirectToAction(nameof(ComplaintDetails), new { id = model.Id });
        }

        // ================================================================
        // 13. Categories — 分类管理 GET
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories
                .Select(c => new AdminCategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ProductCount = c.Products.Count,
                })
                .OrderBy(c => c.Id)
                .ToListAsync();

            ViewBag.CreateModel = new AdminCategoryEditViewModel();

            return View(categories);
        }

        // ================================================================
        // 14. CreateCategory — 新增分类
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(AdminCategoryEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _context.Categories
                    .Select(c => new AdminCategoryViewModel
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Description = c.Description,
                        ProductCount = c.Products.Count,
                    })
                    .OrderBy(c => c.Id)
                    .ToListAsync();

                ViewBag.CreateModel = model;
                TempData["Error"] = "分类名称不能为空。";
                return View("Categories", categories);
            }

            // 检查分类名称是否重复
            var exists = await _context.Categories.AnyAsync(c => c.Name == model.Name);
            if (exists)
            {
                var categories = await _context.Categories
                    .Select(c => new AdminCategoryViewModel
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Description = c.Description,
                        ProductCount = c.Products.Count,
                    })
                    .OrderBy(c => c.Id)
                    .ToListAsync();

                ViewBag.CreateModel = model;
                TempData["Error"] = "分类名称已存在。";
                return View("Categories", categories);
            }

            var category = new Category
            {
                Name = model.Name,
                Description = model.Description,
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = "分类已新增。";
            return RedirectToAction(nameof(Categories));
        }

        // ================================================================
        // 15. EditCategory — 编辑分类
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(AdminCategoryEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "分类名称不能为空。";
                return RedirectToAction(nameof(Categories));
            }

            var category = await _context.Categories.FindAsync(model.Id);
            if (category == null)
            {
                TempData["Error"] = "分类不存在。";
                return RedirectToAction(nameof(Categories));
            }

            // 检查分类名称是否和其他分类重复
            var exists = await _context.Categories.AnyAsync(c => c.Name == model.Name && c.Id != model.Id);
            if (exists)
            {
                TempData["Error"] = "分类名称已存在。";
                return RedirectToAction(nameof(Categories));
            }

            category.Name = model.Name;
            category.Description = model.Description;
            await _context.SaveChangesAsync();

            TempData["Success"] = "分类已更新。";
            return RedirectToAction(nameof(Categories));
        }

        // ================================================================
        // 16. AiLogs — AI 审核日志
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> AiLogs(string? auditType, string? riskLevel)
        {
            var query = _context.AiAuditLogs
                .Include(a => a.User)
                .Include(a => a.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(auditType))
            {
                query = query.Where(a => a.AuditType == auditType);
            }

            if (!string.IsNullOrWhiteSpace(riskLevel))
            {
                query = query.Where(a => a.RiskLevel == riskLevel);
            }

            var logs = await query
                .OrderByDescending(a => a.CreatedAt)
                .Take(200)
                .Select(a => new AdminAiLogListItemViewModel
                {
                    Id = a.Id,
                    UserName = a.User.UserName,
                    AuditType = a.AuditType,
                    RiskLevel = a.RiskLevel,
                    InputSummary = a.InputText.Length > 80
                        ? a.InputText.Substring(0, 80) + "..."
                        : a.InputText,
                    ResultSummary = a.Result.Length > 100
                        ? a.Result.Substring(0, 100) + "..."
                        : a.Result,
                    CreatedAt = a.CreatedAt,
                    ProductId = a.ProductId,
                    ProductTitle = a.Product != null ? a.Product.Title : null,
                })
                .ToListAsync();

            var vm = new AdminAiLogIndexViewModel
            {
                Logs = logs,
                AuditType = auditType,
                RiskLevel = riskLevel,
            };

            return View(vm);
        }

        // ================================================================
        // 17. DeleteCategory — 删除分类
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                TempData["Error"] = "分类不存在。";
                return RedirectToAction(nameof(Categories));
            }

            // 有商品关联的分类不能删除
            if (category.Products.Any())
            {
                TempData["Error"] = "该分类下有商品关联，不能删除。";
                return RedirectToAction(nameof(Categories));
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = "分类已删除。";
            return RedirectToAction(nameof(Categories));
        }
    }
}
