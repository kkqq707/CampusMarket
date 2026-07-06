using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Models;
using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.Data
{
    /// <summary>
    /// 数据库种子数据初始化类
    /// </summary>
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            var context = services.GetRequiredService<ApplicationDbContext>();
            var passwordHasher = new PasswordHasher<User>();

            // 确保数据库已创建
            await context.Database.MigrateAsync();

            var now = DateTime.Now;

            // ================================================================
            // 1. 初始化商品分类
            // ================================================================
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new() { Name = "教材书籍", Description = "教材、考研资料、课外书等" },
                    new() { Name = "数码产品", Description = "手机、耳机、键盘、鼠标、平板等" },
                    new() { Name = "生活用品", Description = "宿舍用品、收纳、台灯等" },
                    new() { Name = "服装鞋包", Description = "衣服、鞋子、包包等" },
                    new() { Name = "运动器材", Description = "球拍、哑铃、瑜伽垫等" },
                    new() { Name = "美妆护肤", Description = "护肤品、美妆工具等" },
                    new() { Name = "其他",       Description = "其他校园闲置物品" },
                };

                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // ================================================================
            // 2. 初始化管理员账号
            // ================================================================
            if (!await context.Users.AnyAsync(u => u.StudentNo == "admin"))
            {
                var admin = new User
                {
                    StudentNo = "admin",
                    UserName = "管理员",
                    RealName = "系统管理员",
                    Phone = "13800000000",
                    Role = UserRole.Admin,
                    IsBlocked = false,
                    CreatedAt = now,
                };
                admin.PasswordHash = passwordHasher.HashPassword(admin, "admin123456");

                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }

            // ================================================================
            // 3. 初始化普通用户
            // ================================================================
            if (!await context.Users.AnyAsync(u => u.Role == UserRole.User))
            {
                var users = new List<User>
                {
                    new() { StudentNo = "2024001", UserName = "小林", RealName = "林同学", Phone = "13800000001", Role = UserRole.User, IsBlocked = false, CreatedAt = now },
                    new() { StudentNo = "2024002", UserName = "小王", RealName = "王同学", Phone = "13800000002", Role = UserRole.User, IsBlocked = false, CreatedAt = now },
                    new() { StudentNo = "2024003", UserName = "小陈", RealName = "陈同学", Phone = "13800000003", Role = UserRole.User, IsBlocked = false, CreatedAt = now },
                    new() { StudentNo = "2024004", UserName = "小刘", RealName = "刘同学", Phone = "13800000004", Role = UserRole.User, IsBlocked = false, CreatedAt = now },
                    new() { StudentNo = "2024005", UserName = "小张", RealName = "张同学", Phone = "13800000005", Role = UserRole.User, IsBlocked = false, CreatedAt = now },
                };

                foreach (var user in users)
                {
                    user.PasswordHash = passwordHasher.HashPassword(user, "123456");
                }

                context.Users.AddRange(users);
                await context.SaveChangesAsync();
            }

            // 查询用户以便后续使用（按 StudentNo）
            var user2024001 = await context.Users.FirstAsync(u => u.StudentNo == "2024001");
            var user2024002 = await context.Users.FirstAsync(u => u.StudentNo == "2024002");
            var user2024003 = await context.Users.FirstAsync(u => u.StudentNo == "2024003");
            var user2024004 = await context.Users.FirstAsync(u => u.StudentNo == "2024004");
            var user2024005 = await context.Users.FirstAsync(u => u.StudentNo == "2024005");

            // 查询分类以便后续使用
            var catBooks = await context.Categories.FirstAsync(c => c.Name == "教材书籍");
            var catDigital = await context.Categories.FirstAsync(c => c.Name == "数码产品");
            var catLife = await context.Categories.FirstAsync(c => c.Name == "生活用品");
            var catFashion = await context.Categories.FirstAsync(c => c.Name == "服装鞋包");
            var catSports = await context.Categories.FirstAsync(c => c.Name == "运动器材");
            var catBeauty = await context.Categories.FirstAsync(c => c.Name == "美妆护肤");
            var catOther = await context.Categories.FirstAsync(c => c.Name == "其他");

            // ================================================================
            // 4. 初始化商品数据
            // ================================================================
            if (!await context.Products.AnyAsync())
            {
                var products = new List<Product>
                {
                    new()
                    {
                        Title = "高等数学同济第七版",
                        Description = "高等数学同济第七版，书页完整，有少量笔记，适合大一新生使用。",
                        Price = 25.00m,
                        ImageUrl = "/images/products/math-book.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catBooks.Id,
                        SellerId = user2024001.Id,
                        CreatedAt = now.AddDays(-14),
                        UpdatedAt = now.AddDays(-14),
                    },
                    new()
                    {
                        Title = "大学英语四级真题资料",
                        Description = "英语四级真题和听力资料，部分题目做过，附带学习笔记。",
                        Price = 18.00m,
                        ImageUrl = "/images/products/english-book.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catBooks.Id,
                        SellerId = user2024002.Id,
                        CreatedAt = now.AddDays(-12),
                        UpdatedAt = now.AddDays(-12),
                    },
                    new()
                    {
                        Title = "罗技无线鼠标",
                        Description = "罗技无线鼠标，使用半年，功能正常，适合宿舍和图书馆使用。",
                        Price = 45.00m,
                        ImageUrl = "/images/products/mouse.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catDigital.Id,
                        SellerId = user2024003.Id,
                        CreatedAt = now.AddDays(-10),
                        UpdatedAt = now.AddDays(-10),
                    },
                    new()
                    {
                        Title = "机械键盘青轴",
                        Description = "机械键盘青轴，按键灵敏，灯光正常，因换新键盘转让。",
                        Price = 88.00m,
                        ImageUrl = "/images/products/keyboard.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catDigital.Id,
                        SellerId = user2024004.Id,
                        CreatedAt = now.AddDays(-9),
                        UpdatedAt = now.AddDays(-9),
                    },
                    new()
                    {
                        Title = "宿舍折叠小桌",
                        Description = "宿舍床上折叠小桌，适合学习和放电脑，轻便好用。",
                        Price = 30.00m,
                        ImageUrl = "/images/products/desk.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catLife.Id,
                        SellerId = user2024005.Id,
                        CreatedAt = now.AddDays(-8),
                        UpdatedAt = now.AddDays(-8),
                    },
                    new()
                    {
                        Title = "LED 护眼台灯",
                        Description = "LED 护眼台灯，三档亮度可调，适合晚上学习使用。",
                        Price = 35.00m,
                        ImageUrl = "/images/products/lamp.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catLife.Id,
                        SellerId = user2024001.Id,
                        CreatedAt = now.AddDays(-7),
                        UpdatedAt = now.AddDays(-7),
                    },
                    new()
                    {
                        Title = "九成新双肩包",
                        Description = "双肩包容量大，适合上课和短途出行，外观干净。",
                        Price = 50.00m,
                        ImageUrl = "/images/products/backpack.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catFashion.Id,
                        SellerId = user2024002.Id,
                        CreatedAt = now.AddDays(-6),
                        UpdatedAt = now.AddDays(-6),
                    },
                    new()
                    {
                        Title = "羽毛球拍一副",
                        Description = "羽毛球拍一副，适合课余运动，附带球拍套。",
                        Price = 40.00m,
                        ImageUrl = "/images/products/badminton.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catSports.Id,
                        SellerId = user2024003.Id,
                        CreatedAt = now.AddDays(-5),
                        UpdatedAt = now.AddDays(-5),
                    },
                    new()
                    {
                        Title = "瑜伽垫",
                        Description = "瑜伽垫使用次数少，干净无破损，适合宿舍健身。",
                        Price = 28.00m,
                        ImageUrl = "/images/products/yoga-mat.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catSports.Id,
                        SellerId = user2024004.Id,
                        CreatedAt = now.AddDays(-4),
                        UpdatedAt = now.AddDays(-4),
                    },
                    new()
                    {
                        Title = "收纳盒三件套",
                        Description = "宿舍收纳盒三件套，可以放衣物、书籍和杂物。",
                        Price = 22.00m,
                        ImageUrl = "/images/products/storage-box.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catLife.Id,
                        SellerId = user2024005.Id,
                        CreatedAt = now.AddDays(-3),
                        UpdatedAt = now.AddDays(-3),
                    },
                    new()
                    {
                        Title = "美妆镜带灯",
                        Description = "带灯美妆镜，亮度可调，外观较新。",
                        Price = 38.00m,
                        ImageUrl = "/images/products/makeup-mirror.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catBeauty.Id,
                        SellerId = user2024001.Id,
                        CreatedAt = now.AddDays(-2),
                        UpdatedAt = now.AddDays(-2),
                    },
                    new()
                    {
                        Title = "二手计算器",
                        Description = "考试用计算器，功能正常，适合理工科课程使用。",
                        Price = 15.00m,
                        ImageUrl = "/images/products/calculator.jpg",
                        Status = ProductStatus.OnSale,
                        CategoryId = catOther.Id,
                        SellerId = user2024002.Id,
                        CreatedAt = now.AddDays(-1),
                        UpdatedAt = now.AddDays(-1),
                    },
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }

            // 查询商品以便后续使用
            var productMath = await context.Products.FirstAsync(p => p.Title == "高等数学同济第七版");
            var productEnglish = await context.Products.FirstAsync(p => p.Title == "大学英语四级真题资料");
            var productMouse = await context.Products.FirstAsync(p => p.Title == "罗技无线鼠标");

            // ================================================================
            // 5. 初始化订单示例数据
            // ================================================================
            if (!await context.Orders.AnyAsync())
            {
                var orders = new List<Order>
                {
                    new()
                    {
                        ProductId = productMath.Id,
                        BuyerId = user2024003.Id,
                        SellerId = user2024001.Id,
                        Status = OrderStatus.Completed,
                        Price = 25.00m,
                        CreatedAt = now.AddDays(-7),
                        PaidAt = now.AddDays(-6),
                        ShippedAt = now.AddDays(-5),
                        CompletedAt = now.AddDays(-4),
                    },
                    new()
                    {
                        ProductId = productEnglish.Id,
                        BuyerId = user2024004.Id,
                        SellerId = user2024002.Id,
                        Status = OrderStatus.Shipped,
                        Price = 18.00m,
                        CreatedAt = now.AddDays(-3),
                        PaidAt = now.AddDays(-2),
                        ShippedAt = now.AddDays(-1),
                    },
                    new()
                    {
                        ProductId = productMouse.Id,
                        BuyerId = user2024005.Id,
                        SellerId = user2024003.Id,
                        Status = OrderStatus.Pending,
                        Price = 45.00m,
                        CreatedAt = now.AddDays(-1),
                    },
                };

                context.Orders.AddRange(orders);
                await context.SaveChangesAsync();

                // 订单1已完成，将对应商品状态改为 Sold
                productMath.Status = ProductStatus.Sold;
                context.Products.Update(productMath);
                await context.SaveChangesAsync();
            }

            // 查询订单以便后续使用
            var orderMath = await context.Orders.FirstAsync(o => o.ProductId == productMath.Id && o.BuyerId == user2024003.Id);
            var orderEnglish = await context.Orders.FirstAsync(o => o.ProductId == productEnglish.Id && o.BuyerId == user2024004.Id);
            var orderMouse = await context.Orders.FirstAsync(o => o.ProductId == productMouse.Id && o.BuyerId == user2024005.Id);

            // ================================================================
            // 6. 初始化私信示例数据
            // ================================================================
            if (!await context.Messages.AnyAsync())
            {
                var messages = new List<Message>
                {
                    new()
                    {
                        SenderId = user2024003.Id,
                        ReceiverId = user2024001.Id,
                        ProductId = productMath.Id,
                        Content = "你好，高数书还在吗？",
                        CreatedAt = now.AddDays(-6).AddHours(8),
                        IsRead = true,
                    },
                    new()
                    {
                        SenderId = user2024001.Id,
                        ReceiverId = user2024003.Id,
                        ProductId = productMath.Id,
                        Content = "还在的，可以在图书馆门口交易。",
                        CreatedAt = now.AddDays(-6).AddHours(9),
                        IsRead = false,
                    },
                    new()
                    {
                        SenderId = user2024004.Id,
                        ReceiverId = user2024002.Id,
                        ProductId = productEnglish.Id,
                        Content = "四级资料可以便宜一点吗？",
                        CreatedAt = now.AddDays(-2).AddHours(10),
                        IsRead = true,
                    },
                    new()
                    {
                        SenderId = user2024002.Id,
                        ReceiverId = user2024004.Id,
                        ProductId = productEnglish.Id,
                        Content = "可以，诚心要的话 15 元。",
                        CreatedAt = now.AddDays(-2).AddHours(11),
                        IsRead = false,
                    },
                    new()
                    {
                        SenderId = user2024005.Id,
                        ReceiverId = user2024003.Id,
                        ProductId = productMouse.Id,
                        Content = "鼠标有没有接收器？",
                        CreatedAt = now.AddHours(-3),
                        IsRead = false,
                    },
                };

                context.Messages.AddRange(messages);
                await context.SaveChangesAsync();
            }

            // ================================================================
            // 7. 初始化评价示例数据
            // ================================================================
            if (!await context.Reviews.AnyAsync())
            {
                var reviews = new List<Review>
                {
                    new()
                    {
                        OrderId = orderMath.Id,
                        ReviewerId = user2024003.Id,
                        TargetUserId = user2024001.Id,
                        Rating = 5,
                        Content = "书本保存得很好，交易也很准时。",
                        CreatedAt = now.AddDays(-4).AddHours(2),
                    },
                    new()
                    {
                        OrderId = orderMath.Id,
                        ReviewerId = user2024001.Id,
                        TargetUserId = user2024003.Id,
                        Rating = 5,
                        Content = "买家沟通顺畅，交易很愉快。",
                        CreatedAt = now.AddDays(-4).AddHours(3),
                    },
                };

                context.Reviews.AddRange(reviews);
                await context.SaveChangesAsync();
            }

            // ================================================================
            // 8. 初始化投诉示例数据
            // ================================================================
            if (!await context.Complaints.AnyAsync())
            {
                var admin = await context.Users.FirstAsync(u => u.StudentNo == "admin");

                var complaints = new List<Complaint>
                {
                    new()
                    {
                        ComplainantId = user2024004.Id,
                        TargetUserId = user2024002.Id,
                        ProductId = productEnglish.Id,
                        OrderId = orderEnglish.Id,
                        Reason = "商品描述中说资料比较完整，但收到后发现部分听力材料缺失，希望管理员协助处理。",
                        EvidenceUrl = null,
                        Status = ComplaintStatus.Pending,
                        AdminReply = null,
                        CreatedAt = now.AddDays(-1).AddHours(5),
                        HandledAt = null,
                    },
                    new()
                    {
                        ComplainantId = user2024005.Id,
                        TargetUserId = user2024003.Id,
                        ProductId = productMouse.Id,
                        OrderId = orderMouse.Id,
                        Reason = "卖家回复较慢，担心交易无法按时完成，希望平台关注。",
                        EvidenceUrl = null,
                        Status = ComplaintStatus.Processing,
                        AdminReply = "已提醒双方继续沟通，如有进一步问题可补充证据。",
                        CreatedAt = now.AddHours(-5),
                        HandledAt = null,
                    },
                };

                context.Complaints.AddRange(complaints);
                await context.SaveChangesAsync();
            }

            // ================================================================
            // 9. 初始化 AI 日志示例数据
            // ================================================================
            if (!await context.AiAuditLogs.AnyAsync())
            {
                var admin = await context.Users.FirstAsync(u => u.StudentNo == "admin");

                var aiLogs = new List<AiAuditLog>
                {
                    new()
                    {
                        UserId = user2024001.Id,
                        ProductId = productMath.Id,
                        AuditType = "ProductAudit",
                        InputText = "高等数学同济第七版，书页完整，有少量笔记。",
                        Result = "AI 审核通过，未发现明显违规内容。",
                        RiskLevel = "Low",
                        CreatedAt = now.AddDays(-14),
                    },
                    new()
                    {
                        UserId = user2024002.Id,
                        ProductId = productEnglish.Id,
                        AuditType = "OptimizeDescription",
                        InputText = "四级资料",
                        Result = "建议补充资料版本、使用情况、是否包含听力材料和交易地点。",
                        RiskLevel = "Low",
                        CreatedAt = now.AddDays(-12),
                    },
                    new()
                    {
                        UserId = admin.Id,
                        ProductId = null,
                        AuditType = "ComplaintAnalysis",
                        InputText = "用户投诉资料缺失",
                        Result = "建议管理员核实商品描述和买家收到的资料是否一致。",
                        RiskLevel = "Medium",
                        CreatedAt = now.AddHours(-5),
                    },
                };

                context.AiAuditLogs.AddRange(aiLogs);
                await context.SaveChangesAsync();
            }

            // ================================================================
            // 10. 修复已存在测试商品的图片路径（每次启动自动执行）
            // ================================================================
            await UpdateSeedProductImagesAsync(context);
        }

        /// <summary>
        /// 修复数据库中已存在测试商品的图片路径
        /// 每次启动时自动运行，根据商品标题关键字匹配对应图片
        /// 不影响用户后续自己上传的商品图片
        /// </summary>
        private static async Task UpdateSeedProductImagesAsync(ApplicationDbContext context)
        {
            // 匹配规则：Title 关键字 → 图片文件名（全部使用 .jpg）
            var mapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "高等数学", "/images/products/math-book.jpg" },
                { "英语",     "/images/products/english-book.jpg" },
                { "四级",     "/images/products/english-book.jpg" },
                { "鼠标",     "/images/products/mouse.jpg" },
                { "键盘",     "/images/products/keyboard.jpg" },
                { "折叠小桌", "/images/products/desk.jpg" },
                { "小桌",     "/images/products/desk.jpg" },
                { "台灯",     "/images/products/lamp.jpg" },
                { "双肩包",   "/images/products/backpack.jpg" },
                { "包",       "/images/products/backpack.jpg" },
                { "羽毛球",   "/images/products/badminton.jpg" },
                { "瑜伽垫",   "/images/products/yoga-mat.jpg" },
                { "收纳盒",   "/images/products/storage-box.jpg" },
                { "美妆镜",   "/images/products/makeup-mirror.jpg" },
                { "计算器",   "/images/products/calculator.jpg" },
            };

            var updatedCount = 0;

            // 查询所有需要修复的商品（排除用户自己上传的图片）
            var allProducts = await context.Products.ToListAsync();

            foreach (var product in allProducts)
            {
                var currentUrl = product.ImageUrl ?? "";

                // 跳过用户自己上传的图片（/uploads/products/ 开头）
                if (currentUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // 如果已经是正确的 jpg 路径，跳过（避免重复更新）
                if (currentUrl.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                    && currentUrl.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase))
                {
                    // 验证是否匹配关键字映射，防止路径错误
                    bool matched = false;
                    foreach (var (keyword, correctPath) in mapping)
                    {
                        if (product.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                            && currentUrl.Equals(correctPath, StringComparison.OrdinalIgnoreCase))
                        {
                            matched = true;
                            break;
                        }
                    }
                    if (matched || currentUrl == "/images/products/default-product.jpg")
                    {
                        continue; // 已正确，跳过
                    }
                }

                // 需要修复：旧路径（空、.png、.svg）或不匹配的路径
                string? newUrl = null;

                // 按关键字匹配对应图片
                foreach (var (keyword, imagePath) in mapping)
                {
                    if (product.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    {
                        newUrl = imagePath;
                        break;
                    }
                }

                // 没有匹配到关键字，使用默认图片
                newUrl ??= "/images/products/default-product.jpg";

                product.ImageUrl = newUrl;
                product.UpdatedAt = DateTime.Now;
                updatedCount++;
            }

            if (updatedCount > 0)
            {
                await context.SaveChangesAsync();
            }
        }
    }
}
