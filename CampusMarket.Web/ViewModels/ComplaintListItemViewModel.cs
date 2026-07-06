using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 投诉列表项视图模型
    /// </summary>
    public class ComplaintListItemViewModel
    {
        public int Id { get; set; }

        /// <summary>
        /// 被投诉人用户名
        /// </summary>
        public string TargetUserName { get; set; } = string.Empty;

        /// <summary>
        /// 投诉理由摘要（前50字）
        /// </summary>
        public string ReasonSummary { get; set; } = string.Empty;

        /// <summary>
        /// 投诉状态
        /// </summary>
        public ComplaintStatus Status { get; set; }

        /// <summary>
        /// 投诉时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 关联商品名称
        /// </summary>
        public string? ProductTitle { get; set; }

        /// <summary>
        /// 关联订单编号
        /// </summary>
        public int? OrderId { get; set; }
    }
}
