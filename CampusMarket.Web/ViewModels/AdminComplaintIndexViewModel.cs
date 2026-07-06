using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员投诉管理索引视图模型
    /// </summary>
    public class AdminComplaintIndexViewModel
    {
        public List<AdminComplaintListItemViewModel> Complaints { get; set; } = new();
        public ComplaintStatus? Status { get; set; }
    }
}
