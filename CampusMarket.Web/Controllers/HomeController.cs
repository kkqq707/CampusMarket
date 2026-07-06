using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Data;
using CampusMarket.Web.Models;
using CampusMarket.Web.Models.Enums;
using CampusMarket.Web.Services;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;
    private readonly IAiService _aiService;

    public HomeController(
        ILogger<HomeController> logger,
        ApplicationDbContext context,
        IAiService aiService)
    {
        _logger = logger;
        _context = context;
        _aiService = aiService;
    }

    /// <summary>
    /// 获取当前登录用户ID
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

    public async Task<IActionResult> Index()
    {
        // 查询最新 8 个在售商品
        var latestProducts = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .Where(p => p.Status == ProductStatus.OnSale)
            .OrderByDescending(p => p.CreatedAt)
            .Take(8)
            .ToListAsync();

        // 查询全部分类，供首页分类入口使用
        var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

        // ========== AI 智能推荐 ==========
        var userId = GetCurrentUserId();
        List<AiRecommendationItemViewModel> aiRecommendations;
        bool isPersonalized = false;

        try
        {
            aiRecommendations = await _aiService.RecommendProductsAsync(userId, 8);
            isPersonalized = userId.HasValue;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "首页 AI 推荐失败，使用空列表");
            aiRecommendations = new List<AiRecommendationItemViewModel>();
            isPersonalized = false;
        }

        var model = new HomeIndexViewModel
        {
            LatestProducts = latestProducts,
            Categories = categories,
            AiRecommendations = aiRecommendations,
            IsPersonalizedRecommendation = isPersonalized,
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
