namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 订单列表页面视图模型
    /// </summary>
    public class OrderIndexViewModel
    {
        /// <summary>
        /// 我买到的订单
        /// </summary>
        public List<OrderListItemViewModel> BoughtOrders { get; set; } = new();

        /// <summary>
        /// 我卖出的订单
        /// </summary>
        public List<OrderListItemViewModel> SoldOrders { get; set; } = new();
    }
}
