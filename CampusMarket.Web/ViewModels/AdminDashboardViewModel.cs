namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员后台仪表盘视图模型
    /// </summary>
    public class AdminDashboardViewModel
    {
        public int UserCount { get; set; }
        public int ProductCount { get; set; }
        public int OnSaleProductCount { get; set; }
        public int SoldProductCount { get; set; }
        public int OrderCount { get; set; }
        public int CompletedOrderCount { get; set; }
        public int PendingComplaintCount { get; set; }
        public int TodayNewProductCount { get; set; }
        public int AiAuditLogCount { get; set; }
    }
}
