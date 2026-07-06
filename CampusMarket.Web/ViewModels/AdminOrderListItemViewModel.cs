using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员订单列表项视图模型
    /// </summary>
    public class AdminOrderListItemViewModel
    {
        public int Id { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string BuyerName { get; set; } = string.Empty;
        public string SellerName { get; set; } = string.Empty;
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
