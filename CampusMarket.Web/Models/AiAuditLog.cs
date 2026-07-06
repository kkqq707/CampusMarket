using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.Models
{
    /// <summary>
    /// AI 审核日志
    /// </summary>
    public class AiAuditLog
    {
        public int Id { get; set; }

        /// <summary>
        /// 操作用户ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 关联商品ID（可为空）
        /// </summary>
        public int? ProductId { get; set; }

        /// <summary>
        /// 输入文本
        /// </summary>
        [Required]
        [MaxLength(2000)]
        [Display(Name = "输入文本")]
        public string InputText { get; set; } = string.Empty;

        /// <summary>
        /// AI 处理结果
        /// </summary>
        [Required]
        [MaxLength(2000)]
        [Display(Name = "处理结果")]
        public string Result { get; set; } = string.Empty;

        /// <summary>
        /// 风险等级（如：Safe / Low / Medium / High）
        /// </summary>
        [Required]
        [MaxLength(20)]
        [Display(Name = "风险等级")]
        public string RiskLevel { get; set; } = "Safe";

        /// <summary>
        /// 审核类型
        /// （ProductAudit / OptimizeDescription / Recommend / ComplaintAnalysis）
        /// </summary>
        [Required]
        [MaxLength(50)]
        [Display(Name = "审核类型")]
        public string AuditType { get; set; } = string.Empty;

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ========== 导航属性 ==========

        /// <summary>
        /// 操作用户
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        /// 关联商品
        /// </summary>
        public Product? Product { get; set; }
    }
}
