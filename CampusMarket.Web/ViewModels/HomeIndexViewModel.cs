using CampusMarket.Web.Models;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 首页视图模型
    /// </summary>
    public class HomeIndexViewModel
    {
        /// <summary>
        /// 最新在售商品列表
        /// </summary>
        public List<Product> LatestProducts { get; set; } = new List<Product>();

        /// <summary>
        /// 全部分类列表
        /// </summary>
        public List<Category> Categories { get; set; } = new List<Category>();

        /// <summary>
        /// AI 推荐商品列表
        /// </summary>
        public List<AiRecommendationItemViewModel> AiRecommendations { get; set; } = new List<AiRecommendationItemViewModel>();

        /// <summary>
        /// 是否为登录用户的个性化推荐
        /// </summary>
        public bool IsPersonalizedRecommendation { get; set; }
    }
}
