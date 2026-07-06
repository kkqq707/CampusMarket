using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员投诉详情视图模型
    /// </summary>
    public class AdminComplaintDetailViewModel
    {
        public int Id { get; set; }
        public int ComplainantId { get; set; }
        public string ComplainantName { get; set; } = string.Empty;
        public string TargetUserName { get; set; } = string.Empty;
        public int TargetUserId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? EvidenceUrl { get; set; }
        public ComplaintStatus Status { get; set; }
        public string? AdminReply { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? HandledAt { get; set; }
        public string? ProductTitle { get; set; }
        public int? ProductId { get; set; }
        public int? OrderId { get; set; }
        public bool TargetUserIsBlocked { get; set; }
    }
}
