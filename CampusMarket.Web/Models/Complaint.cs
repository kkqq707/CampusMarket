using System.ComponentModel.DataAnnotations;
using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.Models
{
    /// <summary>
    /// 投诉实体
    /// </summary>
    public class Complaint
    {
        public int Id { get; set; }

        /// <summary>
        /// 投诉人ID
        /// </summary>
        [Display(Name = "投诉人")]
        public int ComplainantId { get; set; }

        /// <summary>
        /// 被投诉人ID
        /// </summary>
        [Display(Name = "被投诉人")]
        public int TargetUserId { get; set; }

        /// <summary>
        /// 关联商品ID（可为空）
        /// </summary>
        [Display(Name = "关联商品")]
        public int? ProductId { get; set; }

        /// <summary>
        /// 关联订单ID（可为空）
        /// </summary>
        [Display(Name = "关联订单")]
        public int? OrderId { get; set; }

        /// <summary>
        /// 投诉理由
        /// </summary>
        [Required(ErrorMessage = "投诉理由是必填项")]
        [MaxLength(1000, ErrorMessage = "投诉理由最长1000个字符")]
        [Display(Name = "投诉理由")]
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// 证据图片路径
        /// </summary>
        [MaxLength(255, ErrorMessage = "证据图片路径最长255个字符")]
        [Display(Name = "证据图片")]
        public string? EvidenceUrl { get; set; }

        /// <summary>
        /// 投诉状态
        /// </summary>
        [Display(Name = "处理状态")]
        public ComplaintStatus Status { get; set; } = ComplaintStatus.Pending;

        /// <summary>
        /// 管理员回复
        /// </summary>
        [MaxLength(1000, ErrorMessage = "管理员回复最长1000个字符")]
        [Display(Name = "管理员回复")]
        public string? AdminReply { get; set; }

        /// <summary>
        /// 投诉时间
        /// </summary>
        [Display(Name = "投诉时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 处理时间
        /// </summary>
        [Display(Name = "处理时间")]
        public DateTime? HandledAt { get; set; }

        // ========== 导航属性 ==========

        /// <summary>
        /// 投诉人
        /// </summary>
        public User Complainant { get; set; } = null!;

        /// <summary>
        /// 被投诉人
        /// </summary>
        public User TargetUser { get; set; } = null!;

        /// <summary>
        /// 关联商品
        /// </summary>
        public Product? Product { get; set; }

        /// <summary>
        /// 关联订单
        /// </summary>
        public Order? Order { get; set; }
    }
}
