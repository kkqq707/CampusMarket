using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// ============= 数据库注册 =============
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ============= Cookie 认证 =============
builder.Services.AddAuthentication("Cookies")
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

// ============= 用户服务注册 =============
builder.Services.AddScoped<CampusMarket.Web.Services.IUserService, CampusMarket.Web.Services.UserService>();

// ============= 文件上传服务注册 =============
builder.Services.AddScoped<CampusMarket.Web.Services.IFileUploadService, CampusMarket.Web.Services.FileUploadService>();

// ============= AI 服务注册 =============
builder.Services.AddScoped<CampusMarket.Web.Services.IAiService, CampusMarket.Web.Services.AiService>();

// ============= Session =============
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ============= MVC =============
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ============= 初始化数据库种子数据 =============
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedData.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "初始化数据库种子数据时发生错误。");
    }
}

// ============= 中间件管道 =============
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
