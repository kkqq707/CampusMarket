using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Data;
using CampusMarket.Web.Models;
using CampusMarket.Web.Models.Enums;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Services
{
    /// <summary>
    /// AI 功能服务实现 — 使用本地规则模拟 AI，同时预留真实大模型 API 接口位置
    /// </summary>
    public class AiService : IAiService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AiService> _logger;

        // ================================================================
        // 违禁词列表
        // ================================================================
        private static readonly string[] HighRiskKeywords = new[]
        {
            "诈骗", "套现", "贷款", "赌博", "代考", "账号买卖",
            "色情", "枪", "毒品", "翻墙", "假证"
        };

        private static readonly string[] MediumRiskKeywords = new[]
        {
            "加微信", "私聊转账", "不走平台", "先款", "包过",
            "低价秒", "站外联系", "QQ联系", "微信联系", "直接转账"
        };

        // 投诉分析专用高风险关键词
        private static readonly string[] ComplaintHighKeywords = new[]
        {
            "诈骗", "骗钱", "虚假", "收钱不发货", "威胁", "辱骂", "假货", "严重不符"
        };

        // 投诉分析专用中风险关键词
        private static readonly string[] ComplaintMediumKeywords = new[]
        {
            "描述不符", "缺失", "损坏", "迟迟不回复", "不按时", "态度差", "退款"
        };

        public AiService(ApplicationDbContext context, ILogger<AiService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ================================================================
        // 1. AuditProductAsync — 商品智能审核
        // ================================================================
        public async Task<AiAuditResultViewModel> AuditProductAsync(
            int userId,
            string title,
            string description,
            int? productId = null)
        {
            // TODO: 后续可在此处接入真实大模型 API 进行智能审核

            var combinedText = (title + " " + description).Trim();
            var reasons = new List<string>();
            string riskLevel;
            bool isAllowed;
            string result;
            string suggestion;

            // 检测高风险关键词
            var hitHigh = HighRiskKeywords
                .Where(kw => combinedText.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // 检测中风险关键词
            var hitMedium = MediumRiskKeywords
                .Where(kw => combinedText.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (hitHigh.Any())
            {
                riskLevel = "High";
                isAllowed = false;
                reasons.AddRange(hitHigh.Select(kw => $"命中高风险内容：{kw}"));
                result = $"AI 审核发现高风险内容，命中关键词：{string.Join("、", hitHigh)}。商品不允许发布。";
                suggestion = "请删除违规或高风险内容后重新提交。";
            }
            else if (hitMedium.Any())
            {
                riskLevel = "Medium";
                isAllowed = true;
                reasons.AddRange(hitMedium.Select(kw => $"命中中风险内容：{kw}"));
                result = $"AI 审核发现中风险内容，命中关键词：{string.Join("、", hitMedium)}。检测到可能引导站外交易的内容。";
                suggestion = "建议使用平台私信沟通，避免站外交易。";
            }
            else
            {
                riskLevel = "Low";
                isAllowed = true;
                result = "AI 审核通过，未发现明显违规内容。";
                suggestion = "商品描述较为安全，可以发布。";
            }

            // 写入 AiAuditLog（截断文本防止超出数据库限制）
            var inputText = combinedText.Length > 2000 ? combinedText.Substring(0, 2000) : combinedText;
            var resultText = result.Length > 2000 ? result.Substring(0, 2000) : result;

            var log = new AiAuditLog
            {
                UserId = userId,
                ProductId = productId,
                AuditType = "ProductAudit",
                InputText = inputText,
                Result = resultText,
                RiskLevel = riskLevel,
                CreatedAt = DateTime.Now,
            };

            _context.AiAuditLogs.Add(log);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "AI 商品审核完成：UserId={UserId}, ProductId={ProductId}, RiskLevel={RiskLevel}",
                userId, productId, riskLevel);

            return new AiAuditResultViewModel
            {
                RiskLevel = riskLevel,
                Result = result,
                Reasons = reasons,
                IsAllowed = isAllowed,
                Suggestion = suggestion,
            };
        }

        // ================================================================
        // 2. OptimizeDescriptionAsync — 商品描述优化
        // ================================================================
        public async Task<string> OptimizeDescriptionAsync(
            int userId,
            string title,
            string categoryName,
            decimal price,
            string oldDescription)
        {
            // TODO: 后续可在此处接入真实大模型 API 进行描述优化

            var descriptionText = string.IsNullOrWhiteSpace(oldDescription)
                ? "卖家未提供详细描述。"
                : oldDescription;

            var optimizedDescription =
                $"【商品名称】{title}\n" +
                $"【所属分类】{categoryName}\n" +
                $"【转让价格】{price:F2} 元\n" +
                $"【使用情况】该商品为校园闲置物品，整体保存较好，具体情况可参考卖家描述：{descriptionText}\n" +
                $"【适合人群】适合有相关学习、生活或日常使用需求的同学。\n" +
                $"【交易方式】建议通过平台私信沟通，在校园内当面交易。\n" +
                $"【温馨提示】请确认商品状态后再下单，交易过程建议保留聊天记录。";

            // 写入 AiAuditLog
            var inputText = $"标题：{title}\n分类：{categoryName}\n价格：{price:F2}\n原描述：{oldDescription}";
            var truncatedInput = inputText.Length > 2000 ? inputText.Substring(0, 2000) : inputText;
            var truncatedResult = optimizedDescription.Length > 2000
                ? optimizedDescription.Substring(0, 2000)
                : optimizedDescription;

            var log = new AiAuditLog
            {
                UserId = userId,
                AuditType = "OptimizeDescription",
                InputText = truncatedInput,
                Result = truncatedResult,
                RiskLevel = "Low",
                CreatedAt = DateTime.Now,
            };

            _context.AiAuditLogs.Add(log);
            await _context.SaveChangesAsync();

            _logger.LogInformation("AI 描述优化完成：UserId={UserId}", userId);

            return optimizedDescription;
        }

        // ================================================================
        // 3. RecommendProductsAsync — AI 智能推荐
        // ================================================================
        public async Task<List<AiRecommendationItemViewModel>> RecommendProductsAsync(
            int? userId,
            int count = 8)
        {
            var recommendations = new List<AiRecommendationItemViewModel>();
            var recommendedIds = new HashSet<int>();

            if (userId.HasValue)
            {
                // 查询用户历史订单中购买过的商品分类
                var userCategoryIds = await _context.Orders
                    .Where(o => o.BuyerId == userId.Value && o.Status == OrderStatus.Completed)
                    .Select(o => o.Product.CategoryId)
                    .Distinct()
                    .ToListAsync();

                if (userCategoryIds.Any())
                {
                    // 优先推荐同分类的商品
                    var sameCategoryProducts = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Seller)
                        .Where(p => p.Status == ProductStatus.OnSale
                                    && p.SellerId != userId.Value
                                    && userCategoryIds.Contains(p.CategoryId))
                        .OrderByDescending(p => p.CreatedAt)
                        .Take(count)
                        .ToListAsync();

                    foreach (var product in sameCategoryProducts)
                    {
                        if (!recommendedIds.Contains(product.Id))
                        {
                            recommendedIds.Add(product.Id);
                            recommendations.Add(new AiRecommendationItemViewModel
                            {
                                ProductId = product.Id,
                                Title = product.Title,
                                ImageUrl = product.ImageUrl,
                                Price = product.Price,
                                CategoryName = product.Category.Name,
                                SellerName = product.Seller.UserName,
                                Reason = "根据你的交易偏好推荐",
                            });
                        }
                    }

                    // 如果同分类不够，用最新上架商品补足
                    var remaining = count - recommendations.Count;
                    if (remaining > 0)
                    {
                        var latestProducts = await _context.Products
                            .Include(p => p.Category)
                            .Include(p => p.Seller)
                            .Where(p => p.Status == ProductStatus.OnSale
                                        && p.SellerId != userId.Value
                                        && !recommendedIds.Contains(p.Id))
                            .OrderByDescending(p => p.CreatedAt)
                            .Take(remaining)
                            .ToListAsync();

                        foreach (var product in latestProducts)
                        {
                            recommendations.Add(new AiRecommendationItemViewModel
                            {
                                ProductId = product.Id,
                                Title = product.Title,
                                ImageUrl = product.ImageUrl,
                                Price = product.Price,
                                CategoryName = product.Category.Name,
                                SellerName = product.Seller.UserName,
                                Reason = "校园最新上架",
                            });
                        }
                    }
                }
                else
                {
                    // 没有历史数据，推荐最新商品
                    var latestProducts = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Seller)
                        .Where(p => p.Status == ProductStatus.OnSale
                                    && p.SellerId != userId.Value)
                        .OrderByDescending(p => p.CreatedAt)
                        .Take(count)
                        .ToListAsync();

                    foreach (var product in latestProducts)
                    {
                        recommendations.Add(new AiRecommendationItemViewModel
                        {
                            ProductId = product.Id,
                            Title = product.Title,
                            ImageUrl = product.ImageUrl,
                            Price = product.Price,
                            CategoryName = product.Category.Name,
                            SellerName = product.Seller.UserName,
                            Reason = "校园最新上架",
                        });
                    }
                }

                // 写入 AiAuditLog（已登录用户）
                var productTitles = string.Join("、", recommendations.Select(r => r.Title));
                var log = new AiAuditLog
                {
                    UserId = userId.Value,
                    AuditType = "Recommend",
                    InputText = "AI 推荐请求",
                    Result = productTitles.Length > 2000 ? productTitles.Substring(0, 2000) : productTitles,
                    RiskLevel = "Low",
                    CreatedAt = DateTime.Now,
                };

                _context.AiAuditLogs.Add(log);
                await _context.SaveChangesAsync();

                _logger.LogInformation("AI 推荐完成：UserId={UserId}, Count={Count}", userId, recommendations.Count);
            }
            else
            {
                // 未登录用户：推荐最新商品，不写日志（避免 UserId 外键问题）
                var latestProducts = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Seller)
                    .Where(p => p.Status == ProductStatus.OnSale)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(count)
                    .ToListAsync();

                foreach (var product in latestProducts)
                {
                    recommendations.Add(new AiRecommendationItemViewModel
                    {
                        ProductId = product.Id,
                        Title = product.Title,
                        ImageUrl = product.ImageUrl,
                        Price = product.Price,
                        CategoryName = product.Category.Name,
                        SellerName = product.Seller.UserName,
                        Reason = "校园最新上架",
                    });
                }
            }

            return recommendations;
        }

        // ================================================================
        // 4. AnalyzeComplaintAsync — 投诉辅助分析
        // ================================================================
        public async Task<AiComplaintAnalysisViewModel> AnalyzeComplaintAsync(
            int adminUserId,
            int complaintId)
        {
            // TODO: 后续可在此处接入真实大模型 API 进行投诉智能分析

            var complaint = await _context.Complaints
                .Include(c => c.Complainant)
                .Include(c => c.TargetUser)
                .Include(c => c.Product)
                .Include(c => c.Order)
                .FirstOrDefaultAsync(c => c.Id == complaintId);

            if (complaint == null)
            {
                _logger.LogWarning("AI 投诉分析失败：投诉不存在，ComplaintId={ComplaintId}", complaintId);
                return new AiComplaintAnalysisViewModel
                {
                    RiskLevel = "Low",
                    PossibleIssues = new List<string> { "投诉记录不存在" },
                    Suggestion = "无法分析不存在的投诉。",
                    SuggestBlockUser = false,
                    Summary = "投诉记录不存在，请核实投诉ID。",
                };
            }

            // 构建分析文本
            var analysisText = $"投诉理由：{complaint.Reason}";
            if (!string.IsNullOrEmpty(complaint.Product?.Title))
            {
                analysisText += $"\n商品标题：{complaint.Product.Title}";
            }
            if (!string.IsNullOrEmpty(complaint.Product?.Description))
            {
                analysisText += $"\n商品描述：{complaint.Product.Description}";
            }

            var possibleIssues = new List<string>();

            // 检测高风险关键词
            var hitHigh = ComplaintHighKeywords
                .Where(kw => analysisText.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // 检测中风险关键词
            var hitMedium = ComplaintMediumKeywords
                .Where(kw => analysisText.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();

            string riskLevel;
            string suggestion;
            bool suggestBlockUser;
            string summary;

            if (hitHigh.Any())
            {
                riskLevel = "High";
                suggestBlockUser = true;
                possibleIssues.AddRange(hitHigh.Select(kw => $"发现高风险信号：{kw}"));
                suggestion = "建议管理员优先核实证据和聊天记录，必要时封禁被投诉用户。";

                var targetUserName = complaint.TargetUser?.UserName ?? "未知";
                summary = $"投诉分析发现高风险信号，涉及关键词：{string.Join("、", hitHigh)}。" +
                          $"被投诉用户 {targetUserName} 可能需要重点关注，建议结合历史投诉记录综合判断。";
            }
            else if (hitMedium.Any())
            {
                riskLevel = "Medium";
                suggestBlockUser = false;
                possibleIssues.AddRange(hitMedium.Select(kw => $"发现中风险信号：{kw}"));
                suggestion = "建议管理员联系双方补充说明，根据证据判断是否处理。";

                summary = $"投诉分析发现中风险信号，涉及关键词：{string.Join("、", hitMedium)}。" +
                          $"该类问题可能由沟通不畅或误解导致，建议管理员介入调解。";
            }
            else
            {
                riskLevel = "Low";
                suggestBlockUser = false;
                suggestion = "建议继续观察或要求投诉人补充证据。";
                summary = "投诉内容未发现明显风险信号，可能为普通纠纷或信息不足，建议管理员进一步了解情况。";
            }

            // 额外检查：关联订单状态
            if (complaint.Order != null)
            {
                possibleIssues.Add($"关联订单状态：{complaint.Order.Status}");
            }

            // 写入 AiAuditLog
            var inputText = analysisText.Length > 2000 ? analysisText.Substring(0, 2000) : analysisText;
            var resultText = summary.Length > 2000 ? summary.Substring(0, 2000) : summary;

            var log = new AiAuditLog
            {
                UserId = adminUserId,
                ProductId = complaint.ProductId,
                AuditType = "ComplaintAnalysis",
                InputText = inputText,
                Result = resultText,
                RiskLevel = riskLevel,
                CreatedAt = DateTime.Now,
            };

            _context.AiAuditLogs.Add(log);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "AI 投诉分析完成：AdminUserId={AdminUserId}, ComplaintId={ComplaintId}, RiskLevel={RiskLevel}",
                adminUserId, complaintId, riskLevel);

            return new AiComplaintAnalysisViewModel
            {
                RiskLevel = riskLevel,
                PossibleIssues = possibleIssues,
                Suggestion = suggestion,
                SuggestBlockUser = suggestBlockUser,
                Summary = summary,
            };
        }
    }
}
