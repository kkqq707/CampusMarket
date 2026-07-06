using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Services
{
    /// <summary>
    /// AI 功能服务接口
    /// </summary>
    public interface IAiService
    {
        /// <summary>
        /// AI 商品智能审核 — 检测标题和描述中的违规内容
        /// </summary>
        /// <param name="userId">操作用户ID</param>
        /// <param name="title">商品标题</param>
        /// <param name="description">商品描述</param>
        /// <param name="productId">关联商品ID（可为空）</param>
        /// <returns>审核结果</returns>
        Task<AiAuditResultViewModel> AuditProductAsync(
            int userId,
            string title,
            string description,
            int? productId = null);

        /// <summary>
        /// AI 商品描述优化 — 生成更规范的商品描述
        /// </summary>
        /// <param name="userId">操作用户ID</param>
        /// <param name="title">商品标题</param>
        /// <param name="categoryName">所属分类</param>
        /// <param name="price">商品价格</param>
        /// <param name="oldDescription">原始描述</param>
        /// <returns>优化后的描述</returns>
        Task<string> OptimizeDescriptionAsync(
            int userId,
            string title,
            string categoryName,
            decimal price,
            string oldDescription);

        /// <summary>
        /// AI 智能推荐 — 根据用户历史订单推荐商品
        /// </summary>
        /// <param name="userId">用户ID（可为空）</param>
        /// <param name="count">推荐数量</param>
        /// <returns>推荐商品列表</returns>
        Task<List<AiRecommendationItemViewModel>> RecommendProductsAsync(
            int? userId,
            int count = 8);

        /// <summary>
        /// AI 投诉辅助分析 — 管理员查看投诉时辅助分析风险
        /// </summary>
        /// <param name="adminUserId">管理员用户ID</param>
        /// <param name="complaintId">投诉ID</param>
        /// <returns>分析结果</returns>
        Task<AiComplaintAnalysisViewModel> AnalyzeComplaintAsync(
            int adminUserId,
            int complaintId);
    }
}
