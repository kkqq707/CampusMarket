namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// AI 投诉辅助分析视图模型
    /// </summary>
    public class AiComplaintAnalysisViewModel
    {
        /// <summary>
        /// 风险等级：Low / Medium / High
        /// </summary>
        public string RiskLevel { get; set; } = "Low";

        /// <summary>
        /// 可能的问题列表
        /// </summary>
        public List<string> PossibleIssues { get; set; } = new List<string>();

        /// <summary>
        /// 处理建议
        /// </summary>
        public string Suggestion { get; set; } = string.Empty;

        /// <summary>
        /// 是否建议封禁被投诉用户
        /// </summary>
        public bool SuggestBlockUser { get; set; } = false;

        /// <summary>
        /// 综合分析摘要
        /// </summary>
        public string Summary { get; set; } = string.Empty;
    }
}
