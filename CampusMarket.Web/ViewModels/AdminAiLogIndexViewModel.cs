namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员 AI 日志索引页视图模型
    /// </summary>
    public class AdminAiLogIndexViewModel
    {
        /// <summary>
        /// AI 日志列表
        /// </summary>
        public List<AdminAiLogListItemViewModel> Logs { get; set; } = new List<AdminAiLogListItemViewModel>();

        /// <summary>
        /// 按审核类型筛选
        /// </summary>
        public string? AuditType { get; set; }

        /// <summary>
        /// 按风险等级筛选
        /// </summary>
        public string? RiskLevel { get; set; }
    }
}
