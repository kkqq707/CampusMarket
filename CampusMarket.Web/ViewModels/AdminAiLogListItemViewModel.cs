namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员 AI 日志列表项视图模型
    /// </summary>
    public class AdminAiLogListItemViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string AuditType { get; set; } = string.Empty;
        public string RiskLevel { get; set; } = string.Empty;
        public string InputSummary { get; set; } = string.Empty;
        public string ResultSummary { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int? ProductId { get; set; }
        public string? ProductTitle { get; set; }
    }
}
