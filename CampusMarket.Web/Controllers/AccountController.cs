using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CampusMarket.Web.Services;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Controllers
{
    /// <summary>
    /// 账户控制器 — 注册、登录、退出、个人资料
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IUserService userService, ILogger<AccountController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        // ================================================================
        // GET: /Account/Register
        // ================================================================
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // ================================================================
        // POST: /Account/Register
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _userService.RegisterAsync(model);
                TempData["Success"] = "注册成功，请登录。";
                return RedirectToAction("Login");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("StudentNo", ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "注册用户时发生异常。");
                ModelState.AddModelError(string.Empty, "注册失败，请稍后重试。");
                return View(model);
            }
        }

        // ================================================================
        // GET: /Account/Login
        // ================================================================
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // ================================================================
        // POST: /Account/Login
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 验证登录
            var user = await _userService.ValidateLoginAsync(model.Account, model.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "账号或密码错误，或账号已被封禁。");
                return View(model);
            }

            // 构建 Claims
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new("StudentNo", user.StudentNo),
                new(ClaimTypes.Role, user.Role == Models.Enums.UserRole.Admin ? "Admin" : "User"),
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                // 允许刷新过期时间
                AllowRefresh = true,
                // 持久化 Cookie
                IsPersistent = model.RememberMe,
                // RememberMe 为 true 时 7 天，否则为会话 Cookie
                ExpiresUtc = model.RememberMe
                    ? DateTimeOffset.UtcNow.AddDays(7)
                    : null,
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            _logger.LogInformation("用户 {StudentNo} 登录成功。", user.StudentNo);

            // 跳转：如果是本地 returnUrl 则跳转，否则跳转首页
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // ================================================================
        // POST: /Account/Logout
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "已退出登录。";
            _logger.LogInformation("用户已退出登录。");
            return RedirectToAction("Index", "Home");
        }

        // ================================================================
        // GET: /Account/Profile
        // ================================================================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out var userId))
            {
                return RedirectToAction("Login");
            }

            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            return View(user);
        }
    }
}
