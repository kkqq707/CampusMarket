using CampusMarket.Web.Models;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 用户公开主页视图模型
    /// </summary>
    public class UserProfileViewModel
    {
        public int UserId { get; set; }
        public string StudentNo { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? RealName { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsBlocked { get; set; }

        /// <summary>
        /// 平均评分，没有评价时为 0
        /// </summary>
        public double AverageRating { get; set; }

        /// <summary>
        /// 评价总数
        /// </summary>
        public int ReviewCount { get; set; }

        /// <summary>
        /// 收到的评价列表
        /// </summary>
        public List<ReviewItemViewModel> ReceivedReviews { get; set; } = new();

        /// <summary>
        /// 正在出售的商品
        /// </summary>
        public List<Product> OnSaleProducts { get; set; } = new();
    }
}
