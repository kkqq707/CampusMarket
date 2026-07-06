namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// AI 审核结果视图模型
    /// </summary>
    public class AiAuditResultViewModel
    {
        /// <summary>
        /// 风险等级：Low / Medium / High
        /// </summary>
        public string RiskLevel { get; set; } = "Low";

        /// <summary>
        /// 审核结果描述
        /// </summary>
        public string Result { get; set; } = string.Empty;

        /// <summary>
        /// 命中的风险原因列表
        /// </summary>
        public List<string> Reasons { get; set; } = new List<string>();

        /// <summary>
        /// 是否允许继续发布或保存
        /// </summary>
        public bool IsAllowed { get; set; } = true;

        /// <summary>
        /// 建议操作
        /// </summary>
        public string Suggestion { get; set; } = string.Empty;
    }
}
