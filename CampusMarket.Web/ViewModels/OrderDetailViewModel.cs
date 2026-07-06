using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 订单详情视图模型
    /// </summary>
    public class OrderDetailViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public string ProductDescription { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int BuyerId { get; set; }
        public string BuyerName { get; set; } = string.Empty;
        public int SellerId { get; set; }
        public string SellerName { get; set; } = string.Empty;
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public bool IsBuyer { get; set; }
        public bool IsSeller { get; set; }
        public bool CanPay { get; set; }
        public bool CanShip { get; set; }
        public bool CanComplete { get; set; }
        public bool CanCancel { get; set; }
        public bool CanReview { get; set; }
        public bool HasReviewed { get; set; }

        /// <summary>
        /// 该订单已有的评价列表
        /// </summary>
        public List<ReviewItemViewModel> Reviews { get; set; } = new();
    }
}
