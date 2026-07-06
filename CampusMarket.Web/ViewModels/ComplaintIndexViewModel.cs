namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 我的投诉列表视图模型
    /// </summary>
    public class ComplaintIndexViewModel
    {
        /// <summary>
        /// 投诉列表
        /// </summary>
        public List<ComplaintListItemViewModel> Complaints { get; set; } = new();
    }
}
