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
    /// 商品控制器 — 商品列表、详情、发布、编辑、下架
    /// </summary>
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _fileUploadService;
        private readonly IAiService _aiService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(
            ApplicationDbContext context,
            IFileUploadService fileUploadService,
            IAiService aiService,
            ILogger<ProductController> logger)
        {
            _context = context;
            _fileUploadService = fileUploadService;
            _aiService = aiService;
            _logger = logger;
        }

        /// <summary>
        /// 获取当前登录用户ID，未登录返回 null
        /// </summary>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim, out var userId))
            {
                return userId;
            }
            return null;
        }

        // ================================================================
        // GET: /Product  /Product/Index
        // 商品列表
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Index(string? keyword, int? categoryId, string? sort, int page = 1)
        {
            const int pageSize = 8;

            // 基础查询：只查在售商品
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Where(p => p.Status == ProductStatus.OnSale);

            // 关键词搜索
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(p =>
                    p.Title.Contains(keyword) || p.Description.Contains(keyword));
            }

            // 分类筛选
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // 排序
            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderByDescending(p => p.CreatedAt), // 默认 newest
            };

            // 计算总数
            var totalCount = await query.CountAsync();

            // 分页
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 查询分类列表
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

            var model = new ProductListViewModel
            {
                Products = products,
                Categories = categories,
                Keyword = keyword,
                CategoryId = categoryId,
                Sort = sort,
                Page = page < 1 ? 1 : page,
                PageSize = pageSize,
                TotalCount = totalCount,
            };

            return View(model);
        }

        // ================================================================
        // GET: /Product/Details/{id}
        // 商品详情
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // 查询卖家平均评分
            var reviews = await _context.Reviews
                .Where(r => r.TargetUserId == product.SellerId)
                .ToListAsync();

            double avgRating = reviews.Count > 0
                ? Math.Round(reviews.Average(r => r.Rating), 1)
                : 0;

            ViewBag.AvgRating = avgRating;
            ViewBag.ReviewCount = reviews.Count;

            return View(product);
        }

        // ================================================================
        // GET: /Product/Create
        // 发布商品页面
        // ================================================================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            // 检查用户是否被封禁
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null || user.IsBlocked)
            {
                TempData["Error"] = "您的账号已被封禁，不能发布商品。";
                return RedirectToAction("Index", "Home");
            }

            // 查询分类列表
            ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

            return View(new ProductCreateViewModel());
        }

        // ================================================================
        // POST: /Product/Create
        // 发布商品处理
        // ================================================================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model, IFormFile? imageFile)
        {
            // 获取当前用户ID
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 检查是否被封禁
            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null || user.IsBlocked)
            {
                TempData["Error"] = "您的账号已被封禁，不能发布商品。";
                return RedirectToAction("Index", "Home");
            }

            // 检查分类是否存在
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == model.CategoryId);
            if (!categoryExists)
            {
                ModelState.AddModelError("CategoryId", "所选分类不存在，请重新选择。");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
                return View(model);
            }

            // ========== AI 智能审核 ==========
            try
            {
                var auditResult = await _aiService.AuditProductAsync(
                    userId.Value, model.Title, model.Description, null);

                // High 风险或明确不允许发布 → 阻断
                if (auditResult.RiskLevel == "High" || !auditResult.IsAllowed)
                {
                    ViewBag.AiAuditResult = auditResult;
                    ModelState.AddModelError(string.Empty, "AI 审核未通过，请修改商品信息后重新提交。");
                    ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
                    return View(model);
                }

                // Medium 风险 → 允许发布但提示
                if (auditResult.RiskLevel == "Medium")
                {
                    TempData["Warning"] = "AI 检测到商品描述存在中等风险，建议你规范描述并尽量通过平台沟通。";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI 审核服务异常，用户 {UserId} 发布商品时跳过审核", userId);
                TempData["Warning"] = "AI 审核暂时不可用，系统已按普通流程继续处理。";
            }

            // 上传商品图片
            string? imageUrl = null;
            try
            {
                imageUrl = await _fileUploadService.UploadImageAsync(model.ImageFile, "products");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
                ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
                return View(model);
            }

            // 如果没有上传图片，使用默认图片
            if (string.IsNullOrEmpty(imageUrl))
            {
                imageUrl = "/images/products/default-product.jpg";
            }

            var now = DateTime.Now;
            var product = new Product
            {
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Price = model.Price,
                CategoryId = model.CategoryId,
                SellerId = userId.Value,
                ImageUrl = imageUrl,
                Status = ProductStatus.OnSale,
                CreatedAt = now,
                UpdatedAt = now,
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 发布了商品 {ProductId}：{Title}", userId, product.Id, product.Title);

            TempData["Success"] = "商品发布成功！";
            return RedirectToAction("Details", new { id = product.Id });
        }

        // ================================================================
        // GET: /Product/Edit/{id}
        // 编辑商品页面
        // ================================================================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetCurrentUserId();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // 只能商品发布者本人编辑
            if (userId != product.SellerId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            // 加载分类列表
            ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

            var model = new ProductEditViewModel
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                ExistingImageUrl = product.ImageUrl,
                Status = product.Status,
            };

            return View(model);
        }

        // ================================================================
        // POST: /Product/Edit/{id}
        // 编辑商品处理
        // ================================================================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 检查是否被封禁
            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null || user.IsBlocked)
            {
                TempData["Error"] = "您的账号已被封禁，不能编辑商品。";
                return RedirectToAction("Index", "Home");
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // 只能商品发布者本人编辑
            if (userId != product.SellerId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            // 已售出商品不能编辑
            if (product.Status == ProductStatus.Sold)
            {
                TempData["Error"] = "已售出商品不能编辑。";
                return RedirectToAction("Details", new { id });
            }

            // 检查分类是否存在
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == model.CategoryId);
            if (!categoryExists)
            {
                ModelState.AddModelError("CategoryId", "所选分类不存在，请重新选择。");
            }

            if (!ModelState.IsValid)
            {
                model.ExistingImageUrl = product.ImageUrl;
                ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
                return View(model);
            }

            // ========== AI 智能审核 ==========
            try
            {
                var auditResult = await _aiService.AuditProductAsync(
                    userId.Value, model.Title, model.Description, product.Id);

                // High 风险或明确不允许 → 阻断编辑
                if (auditResult.RiskLevel == "High" || !auditResult.IsAllowed)
                {
                    ViewBag.AiAuditResult = auditResult;
                    ModelState.AddModelError(string.Empty, "AI 审核未通过，请修改商品信息后重新提交。");
                    model.ExistingImageUrl = product.ImageUrl;
                    ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
                    return View(model);
                }

                // Medium 风险 → 允许保存但提示
                if (auditResult.RiskLevel == "Medium")
                {
                    TempData["Warning"] = "AI 检测到商品描述存在中等风险，建议你规范描述并尽量通过平台沟通。";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI 审核服务异常，用户 {UserId} 编辑商品 {ProductId} 时跳过审核", userId, product.Id);
                TempData["Warning"] = "AI 审核暂时不可用，系统已按普通流程继续处理。";
            }

            // 上传新图片
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                try
                {
                    var newImageUrl = await _fileUploadService.UploadImageAsync(model.ImageFile, "products");
                    if (!string.IsNullOrEmpty(newImageUrl))
                    {
                        product.ImageUrl = newImageUrl;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("ImageFile", ex.Message);
                    model.ExistingImageUrl = product.ImageUrl;
                    ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
                    return View(model);
                }
            }

            product.Title = model.Title.Trim();
            product.Description = model.Description.Trim();
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;
            product.UpdatedAt = DateTime.Now;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 编辑了商品 {ProductId}", userId, product.Id);

            TempData["Success"] = "商品信息已更新！";
            return RedirectToAction("Details", new { id = product.Id });
        }

        // ================================================================
        // POST: /Product/OffShelf/{id}
        // 下架商品
        // ================================================================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OffShelf(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // 只有商品发布者本人可以下架
            if (userId != product.SellerId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            // 已售出商品不能下架
            if (product.Status == ProductStatus.Sold)
            {
                TempData["Error"] = "已售出商品不能下架。";
                return RedirectToAction("MyProducts");
            }

            // 已下架商品再次下架，提示
            if (product.Status == ProductStatus.OffShelf)
            {
                TempData["Warning"] = "该商品已经是下架状态。";
                return RedirectToAction("MyProducts");
            }

            product.Status = ProductStatus.OffShelf;
            product.UpdatedAt = DateTime.Now;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 下架了商品 {ProductId}", userId, product.Id);

            TempData["Success"] = "商品已下架。";
            return RedirectToAction("MyProducts");
        }

        // ================================================================
        // GET: /Product/MyProducts
        // 我的商品
        // ================================================================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> MyProducts()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.SellerId == userId.Value)
                .OrderByDescending(p => p.UpdatedAt)
                .ToListAsync();

            return View(products);
        }

        // ================================================================
        // POST: /Product/OptimizeDescription
        // AI 描述优化（AJAX 接口）
        // ================================================================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OptimizeDescription(ProductDescriptionOptimizeViewModel model)
        {
            // 获取当前用户ID
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "请先登录后再使用 AI 优化功能。" });
            }

            // 检查是否被封禁
            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null || user.IsBlocked)
            {
                return Json(new { success = false, message = "账号已被封禁，不能使用 AI 优化功能。" });
            }

            // 查询分类名称
            string categoryName = "未分类";
            if (model.CategoryId > 0)
            {
                var category = await _context.Categories.FindAsync(model.CategoryId);
                if (category != null)
                {
                    categoryName = category.Name;
                }
            }

            try
            {
                var optimizedDescription = await _aiService.OptimizeDescriptionAsync(
                    userId.Value,
                    model.Title ?? "",
                    categoryName,
                    model.Price,
                    model.Description ?? ""
                );

                return Json(new { success = true, description = optimizedDescription });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI 描述优化异常，用户 {UserId}", userId);
                return Json(new { success = false, message = "AI 优化暂时不可用，请稍后再试。" });
            }
        }
    }
}
