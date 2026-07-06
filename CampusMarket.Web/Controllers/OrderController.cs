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
    /// 订单控制器 — 我的订单、创建订单、订单详情、付款、发货、收货、取消
    /// </summary>
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderController> _logger;

        public OrderController(ApplicationDbContext context, ILogger<OrderController> logger)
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

        /// <summary>
        /// 当前用户是否为管理员
        /// </summary>
        private bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }

        // ================================================================
        // GET: /Order  /Order/Index
        // 我的订单（我买到的 + 我卖出的）
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUserId = GetCurrentUserId();

            // 查询我作为买家的订单
            var boughtOrders = await _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Buyer)
                .Include(o => o.Seller)
                .Where(o => o.BuyerId == currentUserId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            // 查询我作为卖家的订单
            var soldOrders = await _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Buyer)
                .Include(o => o.Seller)
                .Where(o => o.SellerId == currentUserId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var model = new OrderIndexViewModel
            {
                BoughtOrders = boughtOrders.Select(o => MapToListItem(o)).ToList(),
                SoldOrders = soldOrders.Select(o => MapToListItem(o)).ToList(),
            };

            return View(model);
        }

        // ================================================================
        // GET: /Order/Create?productId=1
        // 创建订单（从商品详情页点击"立即购买"）
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Create(int productId)
        {
            var currentUserId = GetCurrentUserId();

            // 检查用户是否被封禁
            if (await IsCurrentUserBlockedAsync())
            {
                TempData["Error"] = "您的账号已被封禁，不能创建订单。";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            // 查询商品，Include Seller
            var product = await _context.Products
                .Include(p => p.Seller)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                TempData["Error"] = "商品不存在，无法购买。";
                return RedirectToAction("Index", "Product");
            }

            // 商品必须是 OnSale 状态
            if (product.Status != ProductStatus.OnSale)
            {
                TempData["Error"] = "该商品当前不在售，无法购买。";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            // 卖家不能购买自己的商品
            if (product.SellerId == currentUserId)
            {
                TempData["Error"] = "不能购买自己的商品。";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            // 检查同一商品是否已经存在进行中的订单（Pending、Paid、Shipped）
            var existingOrder = await _context.Orders
                .AnyAsync(o => o.ProductId == productId
                    && (o.Status == OrderStatus.Pending
                        || o.Status == OrderStatus.Paid
                        || o.Status == OrderStatus.Shipped));

            if (existingOrder)
            {
                TempData["Error"] = "该商品已有进行中的订单，暂时无法购买。";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            // 创建订单
            var order = new Order
            {
                ProductId = product.Id,
                BuyerId = currentUserId,
                SellerId = product.SellerId,
                Price = product.Price,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.Now,
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {BuyerId} 创建了订单 {OrderId}，商品 {ProductId}，金额 {Price}",
                currentUserId, order.Id, product.Id, order.Price);

            TempData["Success"] = "订单创建成功，请确认付款。";
            return RedirectToAction("Details", new { id = order.Id });
        }

        // ================================================================
        // GET: /Order/Details/{id}
        // 订单详情
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var currentUserId = GetCurrentUserId();

            var order = await _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Buyer)
                .Include(o => o.Seller)
                .Include(o => o.Reviews)
                    .ThenInclude(r => r.Reviewer)
                .Include(o => o.Reviews)
                    .ThenInclude(r => r.TargetUser)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // 权限检查：只有买家、卖家、管理员可以查看
            var isBuyer = order.BuyerId == currentUserId;
            var isSeller = order.SellerId == currentUserId;
            var isAdmin = IsAdmin();

            if (!isBuyer && !isSeller && !isAdmin)
            {
                _logger.LogWarning("用户 {UserId} 尝试查看无权访问的订单 {OrderId}", currentUserId, id);
                return RedirectToAction("AccessDenied", "Home");
            }

            // 判断当前用户是否已经对该订单评价过
            var hasReviewed = order.Reviews.Any(r => r.ReviewerId == currentUserId);

            // 映射评价列表
            var reviewItems = order.Reviews.Select(r => new ReviewItemViewModel
            {
                Id = r.Id,
                ReviewerId = r.ReviewerId,
                ReviewerName = r.Reviewer?.UserName ?? "",
                TargetUserId = r.TargetUserId,
                TargetUserName = r.TargetUser?.UserName ?? "",
                Rating = r.Rating,
                Content = r.Content,
                CreatedAt = r.CreatedAt,
            }).ToList();

            var model = new OrderDetailViewModel
            {
                Id = order.Id,
                ProductId = order.ProductId,
                ProductTitle = order.Product.Title,
                ProductImageUrl = order.Product.ImageUrl,
                ProductDescription = order.Product.Description,
                Price = order.Price,
                BuyerId = order.BuyerId,
                BuyerName = order.Buyer.UserName,
                SellerId = order.SellerId,
                SellerName = order.Seller.UserName,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                PaidAt = order.PaidAt,
                ShippedAt = order.ShippedAt,
                CompletedAt = order.CompletedAt,
                CancelledAt = order.CancelledAt,
                IsBuyer = isBuyer,
                IsSeller = isSeller,
                CanPay = isBuyer && order.Status == OrderStatus.Pending,
                CanShip = isSeller && order.Status == OrderStatus.Paid,
                CanComplete = isBuyer && order.Status == OrderStatus.Shipped,
                CanCancel = (isBuyer || isSeller)
                    && (order.Status == OrderStatus.Pending || order.Status == OrderStatus.Paid),
                CanReview = order.Status == OrderStatus.Completed,
                HasReviewed = hasReviewed,
                Reviews = reviewItems,
            };

            return View(model);
        }

        // ================================================================
        // POST: /Order/Pay/{id}
        // 确认付款（模拟）
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(int id)
        {
            var currentUserId = GetCurrentUserId();

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // 只有买家本人可以操作
            if (order.BuyerId != currentUserId)
            {
                TempData["Error"] = "只有买家本人可以操作。";
                return RedirectToAction("Details", new { id });
            }

            // 当前订单状态必须是 Pending
            if (order.Status != OrderStatus.Pending)
            {
                TempData["Error"] = "当前订单状态不允许付款。";
                return RedirectToAction("Details", new { id });
            }

            order.Status = OrderStatus.Paid;
            order.PaidAt = DateTime.Now;

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 确认付款，订单 {OrderId}", currentUserId, id);

            TempData["Success"] = "付款成功，等待卖家确认交易。";
            return RedirectToAction("Details", new { id });
        }

        // POST: /Order/Ship/{id}
        // 卖家确认交易/发货
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ship(int id)
        {
            var currentUserId = GetCurrentUserId();

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // 只有卖家本人可以操作
            if (order.SellerId != currentUserId)
            {
                TempData["Error"] = "只有卖家本人可以操作。";
                return RedirectToAction("Details", new { id });
            }

            // 当前订单状态必须是 Paid
            if (order.Status != OrderStatus.Paid)
            {
                TempData["Error"] = "当前订单状态不允许确认交付。";
                return RedirectToAction("Details", new { id });
            }

            order.Status = OrderStatus.Shipped;
            order.ShippedAt = DateTime.Now;

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 确认交付，订单 {OrderId}", currentUserId, id);

            TempData["Success"] = "已确认交易，请等待买家确认收货。";
            return RedirectToAction("Details", new { id });
        }

        // POST: /Order/Complete/{id}
        // 买家确认收货，订单完成
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var currentUserId = GetCurrentUserId();

            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // 只有买家本人可以操作
            if (order.BuyerId != currentUserId)
            {
                TempData["Error"] = "只有买家本人可以操作。";
                return RedirectToAction("Details", new { id });
            }

            // 当前订单状态必须是 Shipped
            if (order.Status != OrderStatus.Shipped)
            {
                TempData["Error"] = "当前订单状态不允许确认收货。";
                return RedirectToAction("Details", new { id });
            }

            // 将订单状态改为 Completed
            order.Status = OrderStatus.Completed;
            order.CompletedAt = DateTime.Now;

            // 将对应商品状态改为 Sold
            order.Product.Status = ProductStatus.Sold;
            order.Product.UpdatedAt = DateTime.Now;

            _context.Orders.Update(order);
            _context.Products.Update(order.Product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 确认收货，订单 {OrderId} 完成", currentUserId, id);

            TempData["Success"] = "订单已完成，可以进行评价。";
            return RedirectToAction("Details", new { id });
        }

        // POST: /Order/Cancel/{id}
        // 取消订单
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var currentUserId = GetCurrentUserId();

            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // 只有买家或卖家本人可以操作
            if (order.BuyerId != currentUserId && order.SellerId != currentUserId)
            {
                TempData["Error"] = "您无权取消此订单。";
                return RedirectToAction("Details", new { id });
            }

            // 只有 Pending 或 Paid 状态可以取消
            if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Paid)
            {
                TempData["Error"] = "当前订单状态不允许取消。";
                return RedirectToAction("Details", new { id });
            }

            // 将订单状态改为 Cancelled
            order.Status = OrderStatus.Cancelled;
            order.CancelledAt = DateTime.Now;

            // 如果商品状态不是 Sold，则恢复为 OnSale
            if (order.Product.Status != ProductStatus.Sold)
            {
                order.Product.Status = ProductStatus.OnSale;
                order.Product.UpdatedAt = DateTime.Now;
            }

            _context.Orders.Update(order);
            _context.Products.Update(order.Product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 取消了订单 {OrderId}", currentUserId, id);

            TempData["Success"] = "订单已取消。";
            return RedirectToAction("Details", new { id });
        }

        // ================================================================
        // 辅助方法：将 Order 实体映射为 OrderListItemViewModel
        // ================================================================
        private static OrderListItemViewModel MapToListItem(Order order)
        {
            return new OrderListItemViewModel
            {
                Id = order.Id,
                ProductId = order.ProductId,
                ProductTitle = order.Product.Title,
                ProductImageUrl = order.Product.ImageUrl,
                Price = order.Price,
                BuyerName = order.Buyer.UserName,
                SellerName = order.Seller.UserName,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                PaidAt = order.PaidAt,
                ShippedAt = order.ShippedAt,
                CompletedAt = order.CompletedAt,
                CancelledAt = order.CancelledAt,
                CanViewDetails = true,
            };
        }
    }
}
