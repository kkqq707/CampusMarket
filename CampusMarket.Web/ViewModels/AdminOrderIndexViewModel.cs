using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员订单管理索引视图模型
    /// </summary>
    public class AdminOrderIndexViewModel
    {
        public List<AdminOrderListItemViewModel> Orders { get; set; } = new();
        public OrderStatus? Status { get; set; }
    }
}
