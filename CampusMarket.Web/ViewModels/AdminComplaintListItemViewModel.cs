using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员投诉列表项视图模型
    /// </summary>
    public class AdminComplaintListItemViewModel
    {
        public int Id { get; set; }
        public string ComplainantName { get; set; } = string.Empty;
        public string TargetUserName { get; set; } = string.Empty;
        public string ReasonSummary { get; set; } = string.Empty;
        public ComplaintStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? ProductTitle { get; set; }
        public int? OrderId { get; set; }
    }
}
