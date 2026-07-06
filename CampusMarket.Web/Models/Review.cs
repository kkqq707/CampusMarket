using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.Models
{
    /// <summary>
    /// 评价实体
    /// </summary>
    public class Review
    {
        public int Id { get; set; }

        /// <summary>
        /// 关联订单ID
        /// </summary>
        [Display(Name = "关联订单")]
        public int OrderId { get; set; }

        /// <summary>
        /// 评价者ID
        /// </summary>
        [Display(Name = "评价者")]
        public int ReviewerId { get; set; }

        /// <summary>
        /// 被评价用户ID
        /// </summary>
        [Display(Name = "被评价用户")]
        public int TargetUserId { get; set; }

        /// <summary>
        /// 评分（1-5星）
        /// </summary>
        [Required(ErrorMessage = "评分是必填项")]
        [Range(1, 5, ErrorMessage = "评分必须在1到5之间")]
        [Display(Name = "评分")]
        public int Rating { get; set; }

        /// <summary>
        /// 评价内容
        /// </summary>
        [Required(ErrorMessage = "评价内容不能为空")]
        [MaxLength(500, ErrorMessage = "评价内容最长500个字符")]
        [Display(Name = "评价内容")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 评价时间
        /// </summary>
        [Display(Name = "评价时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ========== 导航属性 ==========

        /// <summary>
        /// 关联订单
        /// </summary>
        public Order Order { get; set; } = null!;

        /// <summary>
        /// 评价者
        /// </summary>
        public User Reviewer { get; set; } = null!;

        /// <summary>
        /// 被评价用户
        /// </summary>
        public User TargetUser { get; set; } = null!;
    }
}
