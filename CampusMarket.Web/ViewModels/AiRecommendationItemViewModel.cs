namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// AI 推荐商品项视图模型
    /// </summary>
    public class AiRecommendationItemViewModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 商品图片URL
        /// </summary>
        public string? ImageUrl { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// 卖家名称
        /// </summary>
        public string SellerName { get; set; } = string.Empty;

        /// <summary>
        /// 推荐理由
        /// </summary>
        public string Reason { get; set; } = string.Empty;
    }
}
